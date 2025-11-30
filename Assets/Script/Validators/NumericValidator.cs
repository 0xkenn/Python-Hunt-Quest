using UnityEngine;
using System.Globalization;

[CreateAssetMenu(fileName = "NumericValidator", menuName = "Validators/Numeric Validator")]
public class NumericValidator : Validator
{
    [Header("Numeric Validation Settings")]
    [Tooltip("Expected numeric value (leave as 0 to accept any number)")]
    public float expectedValue = 0f;
    
    [Tooltip("Check if output matches expected value")]
    public bool checkExactValue = false;
    
    [Tooltip("Tolerance for floating point comparison")]
    public float tolerance = 0.001f;
    
    [Header("Range Validation (Optional)")]
    public bool checkRange = false;
    public float minValue = 0f;
    public float maxValue = 100f;

    public override bool Validate(string output, out string errorMessage)
    {
        errorMessage = "";
        
        // Clean output (remove whitespace, newlines)
        string cleaned = output.Trim();
        
        // Check if empty
        if (string.IsNullOrEmpty(cleaned))
        {
            errorMessage = "Output is empty. Expected a number.";
            return false;
        }
        
        // Try to parse as number
        if (!float.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
        {
            errorMessage = $"Output '{cleaned}' is not a valid number.";
            return false;
        }
        
        // Check exact value if enabled
        if (checkExactValue)
        {
            if (Mathf.Abs(result - expectedValue) > tolerance)
            {
                errorMessage = $"Expected {expectedValue}, but got {result}.";
                return false;
            }
        }
        
        // Check range if enabled
        if (checkRange)
        {
            if (result < minValue || result > maxValue)
            {
                errorMessage = $"Number {result} is outside valid range ({minValue} - {maxValue}).";
                return false;
            }
        }
        
        // All checks passed
        return true;
    }

    public override string GetHint()
    {
        if (checkExactValue)
        {
            return $"Hint: The output should be {expectedValue}";
        }
        
        if (checkRange)
        {
            return $"Hint: The number should be between {minValue} and {maxValue}";
        }
        
        return "Hint: Make sure your code outputs a number using print()";
    }
}