using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCodingTask", menuName = "Coding Tasks/Coding Task")]
public class CodingTask : ScriptableObject
{
    [Header("Task Information")]
    public string taskTitle = "My Coding Challenge";
    
    [TextArea(3, 6)]
    public string taskDescription = "Describe the problem the player needs to solve";
    
    [TextArea(3, 6)]
    public string instructions = "Step-by-step instructions:\n1. ...\n2. ...";
    
    [Header("Code Setup")]
    [TextArea(5, 10)]
    public string initialCode = "# Write your code here\nprint('Hello')";
    
    [Header("Validation")]
    [Tooltip("Add validators to check if player's solution is correct")]
    public List<Validator> validators = new List<Validator>();
    
    [Header("Rewards (Optional)")]
    public int pointsReward = 100;
    public string successMessage = "Well done! Challenge completed!";
    
    /// <summary>
    /// Validates the code output against all validators
    /// </summary>
    public bool ValidateOutput(string output, out string errorMessage)
    {
        errorMessage = "";
        
        // No validators = auto-pass (for testing/tutorial tasks)
        if (validators.Count == 0)
        {
            return true;
        }
        
        // Run all validators
        foreach (Validator validator in validators)
        {
            if (validator == null) continue;
            
            if (!validator.Validate(output, out string validatorError))
            {
                errorMessage = validatorError;
                return false;
            }
        }
        
        // All validators passed
        return true;
    }
    
    /// <summary>
    /// Get combined hints from all validators
    /// </summary>
    public string GetHints()
    {
        if (validators.Count == 0) return "";
        
        string hints = "Hints:\n";
        foreach (Validator validator in validators)
        {
            if (validator != null)
            {
                hints += "• " + validator.GetHint() + "\n";
            }
        }
        return hints;
    }
}