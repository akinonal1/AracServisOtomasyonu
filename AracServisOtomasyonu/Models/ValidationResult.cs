using System;
using System.Collections.Generic;

namespace AracServisOtomasyonu.Models
{
    /// <summary>
    /// Validator katmanından dönen doğrulama sonucunu temsil eder.
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; } = new List<string>();

        public void AddError(string error)
        {
            if (!string.IsNullOrWhiteSpace(error))
            {
                Errors.Add(error);
            }
        }

        public bool GecerliMi()
        {
            return IsValid;
        }

        public string HatalariBirlestir(string ayirici = "\n• ")
        {
            if (IsValid) return string.Empty;
            return "• " + string.Join(ayirici, Errors);
        }
    }
}
