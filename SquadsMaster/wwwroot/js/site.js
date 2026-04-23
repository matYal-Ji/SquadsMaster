/**
 * SquadsMaster — localStorage service
 * All admin state lives here. The server is only a temporary post-box for responses.
 *
 * Keys:
 *   sm:lobby       — { code, title, fields[], createdAt }
 *   sm:responses   — [ ...participant dicts ]
 *   sm:teams       — [ { name, players[] } ]
 *   sm:schedule    — { slots[], unscheduledCount, warningMessage }
 */

const SM = (() => {
    const KEY = {
        lobby: 'sm:lobby',
        responses: 'sm:responses',
        teams: 'sm:teams',
        schedule: 'sm:schedule',
    };

    const save = (key, value) => {
        try { localStorage.setItem(key, JSON.stringify(value)); }
        catch { console.warn('localStorage write failed', key); }
    };

    const load = (key) => {
        try {
            const raw = localStorage.getItem(key);
            return raw ? JSON.parse(raw) : null;
        } catch { return null; }
    };

    const clear = (key) => localStorage.removeItem(key);

    // ── Lobby ──────────────────────────────────────────────────────────────────

    const saveLobby = (lobby) => save(KEY.lobby, lobby);
    const getLobby = () => load(KEY.lobby);
    const clearLobby = () => clear(KEY.lobby);

    // ── Responses ──────────────────────────────────────────────────────────────

    const saveResponses = (rows) => save(KEY.responses, rows);
    const getResponses = () => load(KEY.responses) ?? [];
    const clearResponses = () => clear(KEY.responses);

    // ── Teams ──────────────────────────────────────────────────────────────────

    const saveTeams = (teams) => save(KEY.teams, teams);
    const getTeams = () => load(KEY.teams) ?? [];
    const clearTeams = () => clear(KEY.teams);

    // ── Schedule ───────────────────────────────────────────────────────────────

    const saveSchedule = (result) => save(KEY.schedule, result);
    const getSchedule = () => load(KEY.schedule);
    const clearSchedule = () => clear(KEY.schedule);

    // ── API helpers ────────────────────────────────────────────────────────────

    /**
     * Create a new lobby session on the server (gets a code back),
     * then persist lobby config locally.
     */
    const createLobby = async (title, fields, expiresAt = null) => {
        const res = await fetch('/api/response/create', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ fields, expiresAt }),
        });
        if (!res.ok) throw new Error('Failed to create lobby.');
        const { id, alias, expiresAt: serverExpiry } = await res.json();
        const lobby = { id, alias, title, fields, createdAt: new Date().toISOString(), expiresAt: serverExpiry };
        saveLobby(lobby);
        return lobby;
    };

    /**
     * Fetch responses from the server post-box, merge with any already in localStorage,
     * then stamp the server so it can evict after 1 day.
     */
    const fetchResponses = async () => {
        const lobby = getLobby();
        if (!lobby) throw new Error('No active lobby.');

        const res = await fetch(`/api/response/${lobby.id}`);
        if (!res.ok) throw new Error('Session not found or expired.');

        const data = await res.json();

        // merge fetched responses with any already in localStorage
        const existing = getResponses();
        const existingSet = new Set(existing.map(r => JSON.stringify(r)));
        const merged = [...existing,
        ...data.responses.filter(r => !existingSet.has(JSON.stringify(r)))];
        saveResponses(merged);
        return merged;
    };

    /**
     * Submit participant form to server post-box.
     */
    const submitResponse = async (lobbyId, formData) => {
        const res = await fetch(`/api/response/${lobbyId}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(formData),
        });
        if (res.status === 410) throw new Error('This survey has expired.');
        if (!res.ok) throw new Error('Submission failed.');
        return true;
    };

    const renewLobby = async (newExpiresAt) => {
        const lobby = getLobby();
        if (!lobby) throw new Error('No active lobby.');

        const res = await fetch(`/api/response/${lobby.id}/renew`, {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ expiresAt: newExpiresAt }),
        });
        if (!res.ok) throw new Error('Renewal failed.');
        const data = await res.json();

        // update localStorage with new expiry
        const updated = { ...lobby, expiresAt: data.expiresAt };
        saveLobby(updated);
        return updated;
    };

    /**
     * Upload CSV/JSON file; imported rows are merged locally after the server
     * adds them to the bucket.
     */
    const uploadFile = async (file) => {
        const lobby = getLobby();
        if (!lobby) throw new Error('No active lobby.');

        const form = new FormData();
        form.append('file', file);

        const res = await fetch(`/api/response/${lobby.code}/upload`, {
            method: 'POST',
            body: form,
        });
        if (!res.ok) {
            const err = await res.json().catch(() => ({ error: 'Upload failed.' }));
            throw new Error(err.error);
        }

        // Re-fetch so localStorage is updated
        return fetchResponses();
    };

    /**
     * Ask the server to run Distribute, save teams to localStorage.
     */
    const generateTeams = async (numberOfTeams, skills) => {
        const participants = getResponses();
        if (participants.length === 0) throw new Error('No participant data.');

        const res = await fetch('/api/distribute', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ participants, numberOfTeams, skills }),
        });
        if (!res.ok) {
            const err = await res.json().catch(() => ({ error: 'Distribution failed.' }));
            throw new Error(err.error);
        }

        const teams = await res.json();
        saveTeams(teams);
        return teams;
    };

    /**
     * Ask the server to generate a schedule, save to localStorage.
     */
    const generateSchedule = async (scheduleRequest) => {
        const res = await fetch('/api/schedule', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(scheduleRequest),
        });
        if (!res.ok) {
            const err = await res.json().catch(() => ({ error: 'Schedule generation failed.' }));
            throw new Error(err.error);
        }

        const result = await res.json();
        saveSchedule(result);
        return result;
    };

    /**
     * Delete server post-box; does NOT clear localStorage.
     * Use clearAll() if admin wants a full reset.
     */
    const deleteServerBucket = async () => {
        const lobby = getLobby();
        if (!lobby) return;
        await fetch(`/api/response/${lobby.code}`, { method: 'DELETE' });
    };

    /**
     * Full admin reset: clears localStorage AND server post-box.
     */
    const clearAll = async () => {
        await deleteServerBucket();
        Object.values(KEY).forEach(clear);
    };

    // ── Public API ─────────────────────────────────────────────────────────────

    return {
        // Lobby
        getLobby, saveLobby, clearLobby, createLobby, renewLobby,
        // Responses
        getResponses, saveResponses, clearResponses, fetchResponses, submitResponse, uploadFile,
        // Teams
        getTeams, saveTeams, clearTeams, generateTeams,
        // Schedule
        getSchedule, saveSchedule, clearSchedule, generateSchedule,
        // Misc
        clearAll,
    };
})();