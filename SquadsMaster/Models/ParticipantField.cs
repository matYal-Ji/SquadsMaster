namespace SquadsMaster.Models
{
    public enum FieldType { ShortText, Dropdown, Checkboxes, Date }

    public class ParticipantField
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public FieldType Type { get; set; }
        public List<string> Options { get; set; } = [];
        public bool IsRequired { get; set; } = true;
        public bool IsDefault { get; set; } = false;
    }

    public static class ParticipantFieldDefaults
    {
        public static List<ParticipantField> Get() =>
        [
            new() 
            { 
                Key = "name",            
                Label = "Full Name",        
                Type = FieldType.ShortText,  
                IsRequired = true,  
                IsDefault = true 
            },
            new() 
            { 
                Key = "age",             
                Label = "Age",              
                Type = FieldType.ShortText,  
                IsRequired = true,  
                IsDefault = true 
            },
            new() 
            {
                Key = "gender", 
                Label = "Gender", 
                Type = FieldType.Dropdown, 
                IsRequired = true, 
                IsDefault = true,
                Options = ["Male", "Female", "Non-binary", "Prefer not to say"]
            },
            new() 
            { 
                Key = "business_unit",   
                Label = "Business Unit",    
                Type = FieldType.ShortText,  
                IsRequired = true,  
                IsDefault = true 
            },
            new() 
            {
                Key = "sport_preference", 
                Label = "Sport Preference", 
                Type = FieldType.Checkboxes, 
                IsRequired = false, 
                IsDefault = true,
                Options = ["Badminton", "Table Tennis", "Carrom", "Chess", "All Sports"]
            },
            new() 
            {
                Key = "availability", 
                Label = "Availability", 
                Type = FieldType.Dropdown, 
                IsRequired = false, 
                IsDefault = true,
                Options = ["All Days", "Weekends Only", "Weekdays Only", "Specific Dates", "Not Available"]
            },
            new() 
            {
                Key = "experience", 
                Label = "Experience Level", 
                Type = FieldType.Dropdown, 
                IsRequired = false, 
                IsDefault = true,
                Options = ["0-1 years", "1-3 years", "3-6 years", "6-10 years", "10+ years"]
            },
        ];
    }
}