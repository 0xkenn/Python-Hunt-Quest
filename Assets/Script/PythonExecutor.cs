using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using TMPro;

public class PythonExecutor : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField codeInputField;
    public TMP_InputField outputInputField;
    public Button runButton;
    
    [Header("Task Display")]
    public TMP_Text taskTitleText;
    public TMP_Text taskDescriptionText;
    public TMP_Text instructionsText;
    public TMP_Text feedbackText;
    
    [Header("Current Task")]
    public CodingTask currentTask;

    private string serverUrl = "http://localhost:8000/execute";

    void Start()
    {
        runButton.onClick.AddListener(OnRunButtonClicked);
        LoadTask(currentTask);
    }

    /// <summary>
    /// Load a coding task into the UI
    /// </summary>
    public void LoadTask(CodingTask task)
    {
        if (task == null)
        {
            Debug.LogWarning("No task assigned!");
            return;
        }
        
        currentTask = task;
        
        // Update UI
        if (taskTitleText) taskTitleText.text = task.taskTitle;
        if (taskDescriptionText) taskDescriptionText.text = task.taskDescription;
        if (instructionsText) instructionsText.text = task.instructions;
        
        // Set initial code
        codeInputField.text = task.initialCode;
        
        // Clear outputs
        outputInputField.text = "";
        if (feedbackText) feedbackText.text = "";
    }

    void OnRunButtonClicked()
    {
        string code = codeInputField.text;
        
        if (string.IsNullOrEmpty(code))
        {
            outputInputField.text = "Please enter some code!";
            return;
        }

        StartCoroutine(ExecuteCodeOnServer(code));
    }

    IEnumerator ExecuteCodeOnServer(string code)
    {
        outputInputField.text = "Executing...";
        if (feedbackText) feedbackText.text = "";
        
        string jsonData = JsonUtility.ToJson(new CodeRequest { code = code });
        
        using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            // Handle network failure
            if (request.result != UnityWebRequest.Result.Success)
            {
                outputInputField.text = "Network Error: " + request.error;
                yield break;
            }

            // Parse response
            string responseText = request.downloadHandler.text;
            CodeResponse response = JsonUtility.FromJson<CodeResponse>(responseText);

            // Handle Python execution error
            if (!string.IsNullOrEmpty(response.error))
            {
                outputInputField.text = "Execution Error:\n" + response.error;
                if (feedbackText) feedbackText.text = "❌ Code failed to execute";
                yield break;
            }

            // Show output
            outputInputField.text = response.output;

            // Validate output if we have a task
            if (currentTask != null)
            {
                ValidateTaskOutput(response.output);
            }
        }
    }

    /// <summary>
    /// Validate output against current task's validators
    /// </summary>
    void ValidateTaskOutput(string output)
    {
        if (currentTask == null) return;
        
        bool isValid = currentTask.ValidateOutput(output, out string errorMessage);
        
        if (isValid)
        {
            // Success!
            if (feedbackText)
            {
                feedbackText.text = $"[SUCCESS] {currentTask.successMessage}\n+{currentTask.pointsReward} points";
                feedbackText.color = Color.green;
            }
            Debug.Log("Task completed successfully!");
        }
        else
        {
            // Failed validation
            if (feedbackText)
            {
                feedbackText.text = $"[FAILED] {errorMessage}\n\n{currentTask.GetHints()}";
                feedbackText.color = Color.red;
            }
        }
    }
}

[System.Serializable]
public class CodeRequest
{
    public string code;
}

[System.Serializable]
public class CodeResponse
{
    public string output;
    public string error;
    public float execution_time;
}