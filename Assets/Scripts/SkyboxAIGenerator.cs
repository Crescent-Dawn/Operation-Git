// SkyboxAIGenerator.cs
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using Newtonsoft.Json;

public class SkyboxAIGenerator : MonoBehaviour
{
    private const string API_URL = "https://backend.blockadelabs.com/api/v1/skybox";
    private string apiKey = "YOUR_SKYBOX_AI_API_KEY"; // Get from skybox.blockadelabs.com
    
    [Header("Skybox Settings")]
    [SerializeField] private Material skyboxMaterial;
    
    public void GenerateSkybox(string prompt)
    {
        StartCoroutine(GenerateSkyboxCoroutine(prompt));
    }
    
    IEnumerator GenerateSkyboxCoroutine(string prompt)
    {
        // Step 1: Request generation
        var requestData = new
        {
            prompt = prompt,
            skybox_style_id = 2, // Fantasy style
            api_key = apiKey
        };
        
        string jsonData = JsonConvert.SerializeObject(requestData);
        
        using (UnityWebRequest request = UnityWebRequest.Post(API_URL, jsonData, "application/json"))
        {
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                var response = JsonConvert.DeserializeObject<SkyboxResponse>(request.downloadHandler.text);
                yield return PollForCompletion(response.id);
            }
        }
    }
    
    IEnumerator PollForCompletion(int id)
    {
        while (true)
        {
            using (UnityWebRequest request = UnityWebRequest.Get($"{API_URL}/{id}?api_key={apiKey}"))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonConvert.DeserializeObject<SkyboxStatusResponse>(request.downloadHandler.text);
                    
                    if (response.status == "complete")
                    {
                        yield return DownloadAndApplySkybox(response.file_url);
                        break;
                    }
                }
            }
            
            yield return new WaitForSeconds(2f);
        }
    }
    
    IEnumerator DownloadAndApplySkybox(string imageUrl)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(imageUrl))
        {
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D skyboxTexture = DownloadHandlerTexture.GetContent(request);
                ApplySkyboxTexture(skyboxTexture);
            }
        }
    }
    
    void ApplySkyboxTexture(Texture2D equirectangular)
    {
        // Create cubemap from equirectangular
        Cubemap cubemap = new Cubemap(2048, TextureFormat.RGB24, false);
        
        // Convert equirectangular to cubemap (simplified)
        // In production, use a proper conversion shader
        Color[] pixels = equirectangular.GetPixels();
        cubemap.SetPixels(pixels, CubemapFace.PositiveX);
        // ... repeat for all faces
        cubemap.Apply();
        
        skyboxMaterial.SetTexture("_Tex", cubemap);
        RenderSettings.skybox = skyboxMaterial;
    }
    
    [System.Serializable]
    public class SkyboxResponse
    {
        public int id;
        public string status;
    }
    
    [System.Serializable]
    public class SkyboxStatusResponse
    {
        public string status;
        public string file_url;
    }
}