using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class BarrelAnimator : MonoBehaviour
{
    [Header("Frames de la explosión (se asignan solos si están vacíos)")]
    public Sprite[] explosionFrames;

    [Range(1, 60)]
    public int framesPerSecond = 15;
    public bool playOnStart = false;
    public bool loop = false;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private float timer;
    private int currentFrame;
    private bool playing;
    private bool editorFrameSet;
    private bool detonated;

    public float AnimationDuration =>
        explosionFrames != null && explosionFrames.Length > 0
            ? (float)explosionFrames.Length / framesPerSecond
            : 0f;

    private void OnValidate()
    {
        if (Application.isPlaying) return;
        AplicarVistaPreviaEditor();
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        if (animator != null) animator.enabled = false;

        if (explosionFrames == null || explosionFrames.Length == 0)
            CargarFramesAutomaticos();

        if (!Application.isPlaying)
        {
            AplicarVistaPreviaEditor();
        }
        else if (playOnStart && explosionFrames.Length > 0)
        {
            Play();
        }
    }

    private void AplicarVistaPreviaEditor()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator != null) animator.enabled = false;

        if (explosionFrames == null || explosionFrames.Length == 0)
            CargarFramesAutomaticos();

        if (explosionFrames.Length > 0)
        {
            spriteRenderer.sprite = explosionFrames[0];
            editorFrameSet = true;
        }
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (!editorFrameSet)
            {
                AplicarVistaPreviaEditor();
            }
            return;
        }
#endif

        if (!playing || explosionFrames.Length == 0) return;

        timer += Time.deltaTime;
        float frameTime = 1f / framesPerSecond;

        while (timer >= frameTime)
        {
            timer -= frameTime;
            currentFrame++;

            if (currentFrame >= explosionFrames.Length)
            {
                if (loop)
                    currentFrame = 0;
                else
                {
                    currentFrame = explosionFrames.Length - 1;
                    playing = false;
                }
            }

            spriteRenderer.sprite = explosionFrames[currentFrame];
        }
    }

    private void CargarFramesAutomaticos()
    {
        string nombreBase = ObtenerNombreBase();
        if (string.IsNullOrEmpty(nombreBase)) return;

        var todos = Resources.FindObjectsOfTypeAll<Sprite>();
        var frames = new System.Collections.Generic.List<Sprite>();

        for (int i = 1; i <= 6; i++)
        {
            Sprite encontrado = null;

            foreach (var s in todos)
            {
                string spriteName = s.name;
                if (spriteName.EndsWith("_0"))
                    spriteName = spriteName.Substring(0, spriteName.Length - 2);

                if (spriteName == nombreBase + "_explode_" + i ||
                    spriteName == nombreBase + "_explode" + i)
                {
                    encontrado = s;
                    break;
                }
            }

            if (encontrado != null)
                frames.Add(encontrado);
        }

        explosionFrames = frames.ToArray();
    }

    private string ObtenerNombreBase()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null) return null;
        string nombre = spriteRenderer.sprite.name;

        if (nombre.Contains("light_idle")) return "object_barrel_light";
        if (nombre.Contains("life_idle")) return "object_barrel_life";
        if (nombre.Contains("heavy_idle")) return "object_barrel_heavy";

        if (nombre.Contains("light")) return "object_barrel_light";
        if (nombre.Contains("life")) return "object_barrel_life";
        if (nombre.Contains("heavy")) return "object_barrel_heavy";

        return null;
    }

    public void Play()
    {
        currentFrame = 0;
        timer = 0f;
        playing = true;
        if (explosionFrames.Length > 0)
            spriteRenderer.sprite = explosionFrames[0];
    }

    public void Detonar()
    {
        if (detonated) return;

        detonated = true;
        Play();
    }
}
