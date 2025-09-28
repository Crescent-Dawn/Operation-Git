using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SkyboxGenerator : MonoBehaviour
{
    public Material skyboxMaterial; // Assign in inspector

    public void GenerateSkybox(string prompt)
    {
        StartCoroutine(SendPrompt(prompt));
    }

    IEnumerator SendPrompt(string prompt)
    {
        string url = "http://localhost:5000/generate_skybox"; // your backend endpoint
        WWWForm form = new WWWForm();
        form.AddField("prompt", prompt);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                byte[] imageData = www.downloadHandler.data;
                Texture2D tex = new Texture2D(2048, 1024);
                tex.LoadImage(imageData);

                skyboxMaterial.SetTexture("_MainTex", tex);
                RenderSettings.skybox = skyboxMaterial;
                DynamicGI.UpdateEnvironment();
            }
        }
    }
}
