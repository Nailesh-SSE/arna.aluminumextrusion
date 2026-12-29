namespace Arna.Aluminium.Extrusion.Web.Components.UI;

/// <summary>
/// Specifies input character filtering and formatting restrictions for form fields.
/// </summary>
public enum InputFilterMode
{
    /// <summary>Allows all characters without restriction (e.g. addresses, descriptions, remarks, urls).</summary>
    None = 0,

    /// <summary>Restricts input strictly to numeric digits (0-9). Disallows letters and special characters (e.g. Pincodes, Cavity Count, Sequence numbers).</summary>
    DigitsOnly = 1,

    /// <summary>Restricts input to positive decimal numbers (digits and at most one decimal point). (e.g. Weights, Dimensions, Tolerances, Rates).</summary>
    DecimalNumber = 2,

    /// <summary>Restricts input to numbers and standard phone formatting chars: +, -, space, brackets.</summary>
    PhoneNumber = 3,

    /// <summary>Restricts input to letters and spaces only. Disallows numbers and special characters (e.g. First Name, Last Name, City Name).</summary>
    AlphaOnly = 4,

    /// <summary>Restricts input strictly to letters and numbers without spaces or special characters (e.g. GSTIN, PAN, Serial Numbers).</summary>
    AlphaNumericOnly = 5,

    /// <summary>Restricts input to letters, numbers, and spaces only. Disallows punctuation and symbols (e.g. Item Name, Alloy Name, Profile Name, Titles).</summary>
    AlphaNumericWithSpaces = 6,

    /// <summary>Restricts input to uppercase alphanumeric characters, hyphens, and underscores (e.g. ITEM-01, CUST-100, DIE-6063-ARCH).</summary>
    Code = 7,

    /// <summary>Standard email characters (alphanumeric, @, ., _, -, +). Disallows spaces and invalid punctuation.</summary>
    Email = 8,

    /// <summary>Password input: all characters and symbols allowed.</summary>
    Password = 9
}

