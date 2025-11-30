using UnityEngine;

/// <summary>
/// Base class for all code output validators
/// Extend this to create new validation types
/// </summary>
public abstract class Validator : ScriptableObject
{
    [Header("Validator Info")]
    [TextArea(2, 4)]
    public string validatorDescription = "Describe what this validator checks";
    
    /// <summary>
    /// Override this method to implement validation logic
    /// </summary>
    /// <param name="output">The output from Python execution</param>
    /// <param name="errorMessage">Set this if validation fails</param>
    /// <returns>True if validation passes, false otherwise</returns>
    public abstract bool Validate(string output, out string errorMessage);
    
    /// <summary>
    /// Optional: Override to provide hints when validation fails
    /// </summary>
    public virtual string GetHint()
    {
        return "Check your output and try again.";
    }
}