using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ParcelTrack.Validation
{
    public class TrackingCodeAttribute : ValidationAttribute
    {
        public TrackingCodeAttribute()
        {
            ErrorMessage = "Tracking code must look like PT-123456";
        }

        public override bool IsValid(object? value)
        {
            // Required handles empty values
            if (value == null || value.ToString() == "")
            {
                return true;
            }

            string code = value.ToString()!;

            return Regex.IsMatch(code, @"^PT-\d{6}$");
        }
    }
}