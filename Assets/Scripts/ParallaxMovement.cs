using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxMovement : MonoBehaviour
{
    [Header("Follow")]
    public Transform target;                 // Tu Player (arrástralo en el Inspector)
    public Vector2 followOffset = Vector2.zero; // Ajuste fino (ej: x = -1 si lo quieres un poquito corrido)
    public float fixedZ = 9.92f;             // Mantener el fondo detrás

    [Header("Parallax")]
    [Range(0.01f, 1f)]
    public float parallaxSpeed = 0.2f;

    public bool useCameraAsReference = true; // true: usa cámara para el offset, false: usa target

    Transform cam;
    Vector3 refStartPos;
    float distanceX;

    GameObject[] backgrounds;
    Material[] mat;
    float[] backSpeed;

    float farthestBack;

    void Start()
    {
        cam = Camera.main.transform;

        // Si no asignas target, intenta buscar por tag "Player"
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }

        Transform reference = useCameraAsReference ? cam : target;
        refStartPos = reference != null ? reference.position : cam.position;

        int backCount = transform.childCount;
        mat = new Material[backCount];
        backSpeed = new float[backCount];
        backgrounds = new GameObject[backCount];

        for (int i = 0; i < backCount; i++)
        {
            backgrounds[i] = transform.GetChild(i).gameObject;
            mat[i] = backgrounds[i].GetComponent<Renderer>().material;
        }

        BackSpeedCalculate(backCount);
    }

    void BackSpeedCalculate(int backCount)
    {
        farthestBack = 0f;

        for (int i = 0; i < backCount; i++)
        {
            float dist = backgrounds[i].transform.position.z - cam.position.z;
            if (dist > farthestBack) farthestBack = dist;
        }

        if (farthestBack == 0f) farthestBack = 0.0001f;

        for (int i = 0; i < backCount; i++)
        {
            backSpeed[i] = 1 - (backgrounds[i].transform.position.z - cam.position.z) / farthestBack;
        }
    }

    void LateUpdate()
    {
        // 1) Seguir al personaje (centrar el background con el player)
        if (target != null)
        {
            transform.position = new Vector3(
                target.position.x + followOffset.x,
                target.position.y + followOffset.y,
                fixedZ
            );
        }

        // 2) Parallax por offset de textura (en X)
        Transform reference = useCameraAsReference ? cam : target;
        if (reference == null) reference = cam;

        distanceX = reference.position.x - refStartPos.x;

        for (int i = 0; i < backgrounds.Length; i++)
        {
            float speed = backSpeed[i] * parallaxSpeed;
            mat[i].SetTextureOffset("_MainTex", new Vector2(distanceX, 0f) * speed);
        }
    }
}