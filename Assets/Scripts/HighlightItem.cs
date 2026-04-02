using System.Collections.Generic;
using UnityEngine;

public class HighlightItem : MonoBehaviour
{
    [Header("Highlight")]
    public Color HighlightColor = Color.green;
    public float Intensity = 2f;


    [Header("Animation")]
    public bool Pulse = true;
    public float PulseSpeed = 2f;

    private class MatData
    {
        public Material mat;
        public Color baseEmission;
    }

    private readonly List<MatData> materials = new List<MatData>(64);
    private bool highlighting;
    private float endTime;

    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        CacheMaterials();
    }
    private void Start()
    {
        HighlightForSeconds(20);
    }

    void OnDisable()
    {
        HighlightOff();
    }

    void OnDestroy()
    {
        // Destroy instantiated materials
        for (int i = 0; i < materials.Count; i++)
        {
            if (materials[i].mat != null)
                Destroy(materials[i].mat);
        }

        materials.Clear();
    }

    /// <summary>
    /// Highlight object + children for fixed seconds
    /// (base emission → green → base emission)
    /// </summary>
    public void HighlightForSeconds(float seconds)
    {
        if (materials.Count == 0)
            CacheMaterials();

        highlighting = true;
        endTime = Time.time + seconds;

        for (int i = 0; i < materials.Count; i++)
        {
            var m = materials[i].mat;
            if (!m) continue;
            m.EnableKeyword("_EMISSION");
        }
    }

    /// <summary>
    /// Restore original emission immediately
    /// </summary>
    public void HighlightOff()
    {
        highlighting = false;

        for (int i = 0; i < materials.Count; i++)
        {
            var data = materials[i];
            if (!data.mat) continue;

            data.mat.SetColor(EmissionColorID, data.baseEmission);
        }
    }

    /// <summary>
    /// Call if new renderers are added at runtime (GLB load, spawn)
    /// </summary>
    public void Refresh()
    {
        for (int i = 0; i < materials.Count; i++)
            if (materials[i].mat != null)
                Destroy(materials[i].mat);

        materials.Clear();
        CacheMaterials();
    }

    void Update()
    {
      

        if (!highlighting) return;

        if (Time.time >= endTime)
        {
            HighlightOff();
            return;
        }

        float t;

        if (Pulse)
            t = Mathf.PingPong(Time.time * PulseSpeed, 1f);
        else
            t = 1f;

        for (int i = 0; i < materials.Count; i++)
        {
            var data = materials[i];
            if (!data.mat) continue;

            Color target = HighlightColor * Intensity;
            Color emissive = Color.Lerp(data.baseEmission, target, t);

            data.mat.SetColor(EmissionColorID, emissive);
        }
        
    }

    private void CacheMaterials()
    {
        var renderers = GetComponentsInChildren<Renderer>(true);

        for (int r = 0; r < renderers.Length; r++)
        {
            var mats = renderers[r].materials; // instantiates once

            for (int m = 0; m < mats.Length; m++)
            {
                var mat = mats[m];
                if (!mat) continue;

                if (!mat.HasProperty(EmissionColorID)) continue;

                mat.EnableKeyword("_EMISSION");

                Color baseEmission = Color.black;

                if (mat.IsKeywordEnabled("_EMISSION"))
                    baseEmission = mat.GetColor(EmissionColorID);

                materials.Add(new MatData
                {
                    mat = mat,
                    baseEmission = baseEmission
                });
            }
        }
    }
    public void HighlightRight()
    {
        HighlightColor = Color.green;
        HighlightForSeconds(5);

    }
    public void HighlightWrong()
    {
        HighlightColor = Color.red;
        HighlightForSeconds(5);
    }


}
