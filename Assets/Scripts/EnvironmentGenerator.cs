// EnvironmentGenerator.cs
using UnityEngine;
using System.Collections;

public class EnvironmentGenerator : MonoBehaviour
{
    [Header("Generation Methods")]
    [SerializeField] private SkyboxAIGenerator skyboxGenerator;
    [SerializeField] private Transform transformRoom;
    [SerializeField] private GameObject loadingIndicator;
    
    [Header("Environment Settings")]
    [SerializeField] private Light directionalLight;
    [SerializeField] private Material fogMaterial;
    
    private bool isGenerating = false;
    
    public void GenerateFromPrompt(string prompt)
    {
        if (isGenerating) return;
        
        StartCoroutine(GenerateEnvironment(prompt));
    }
    
    IEnumerator GenerateEnvironment(string prompt)
    {
        isGenerating = true;
        
        // Show loading
        if (loadingIndicator) loadingIndicator.SetActive(true);
        
        // Fade out current environment
        yield return FadeEnvironment(0f);
        
        // Generate new skybox
        skyboxGenerator.GenerateSkybox(prompt);
        
        // Wait for generation (adjust based on API)
        yield return new WaitForSeconds(10f);
        
        // Apply environment-specific settings
        ApplyEnvironmentSettings(prompt);
        
        // Fade in new environment
        yield return FadeEnvironment(1f);
        
        // Hide loading
        if (loadingIndicator) loadingIndicator.SetActive(false);
        
        isGenerating = false;
    }
    
    void ApplyEnvironmentSettings(string prompt)
    {
        prompt = prompt.ToLower();
        
        if (prompt.Contains("galaxy") || prompt.Contains("space"))
        {
            RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.2f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.1f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.01f;
            directionalLight.intensity = 0.2f;
        }
        else if (prompt.Contains("forest"))
        {
            RenderSettings.ambientLight = new Color(0.2f, 0.3f, 0.2f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.4f, 0.5f, 0.4f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 5f;
            RenderSettings.fogEndDistance = 50f;
            directionalLight.intensity = 0.8f;
        }
        else if (prompt.Contains("underwater"))
        {
            RenderSettings.ambientLight = new Color(0.1f, 0.3f, 0.4f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.1f, 0.4f, 0.5f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.1f;
            directionalLight.intensity = 0.4f;
        }
    }
    
    IEnumerator FadeEnvironment(float targetAlpha)
    {
        // Implement fade effect
        float duration = 1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f - targetAlpha, targetAlpha, elapsed / duration);
            // Apply to post-processing or fade panel
            yield return null;
        }
    }
}