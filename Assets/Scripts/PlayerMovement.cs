using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public int playerIndex;

    private Vector2 moveInput;
    private Vector2 lastDirection = Vector2.down;

    private Gamepad gamepad;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // UI
    public GameObject interactUI;

    public SpriteRenderer triangleIcon;
    public SpriteRenderer circleIcon;
    public SpriteRenderer squareIcon;
    public SpriteRenderer crossIcon;

    private float blinkSpeed = 3f;
    private SpriteRenderer currentIcon;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (Gamepad.all.Count > playerIndex)
        {
            gamepad = Gamepad.all[playerIndex];
        }

        HideAllIcons();
        if (interactUI != null)
            interactUI.SetActive(false);
    }

    void Update()
    {
        if (gamepad == null) return;

        moveInput = gamepad.leftStick.ReadValue();

        float speedValue = moveInput.magnitude;

        if (speedValue < 0.2f)
            speedValue = 0f;

        if (speedValue > 0)
        {
            lastDirection = moveInput.normalized;
        }

        Vector2 animDir = (speedValue > 0) ? moveInput : lastDirection;

        float blendX = Mathf.Abs(animDir.x);

        animator.SetFloat("MoveX", blendX);
        animator.SetFloat("MoveY", animDir.y);
        animator.SetFloat("Speed", speedValue);

        if (animDir.x > 0.1f)
            spriteRenderer.flipX = true;
        else if (animDir.x < -0.1f)
            spriteRenderer.flipX = false;

        //  piscar
        if (interactUI != null && interactUI.activeSelf && currentIcon != null)
        {
            float alpha = Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed));
            Color c = currentIcon.color;
            c.a = Mathf.Lerp(0.3f, 1f, alpha);
            currentIcon.color = c;
        }

        //  esconder UI se não tiver perto de nada
        if (!IsNearAnyInteraction())
        {
            ShowInteractUI(false, "");
        }
    }

    void FixedUpdate()
    {
        if (gamepad == null) return;

        rb.linearVelocity = moveInput * speed;
    }

    public void ChangeColor(Color newColor)
    {
        spriteRenderer.color = newColor;
    }

    public void PlayInteractEffect()
    {
        StartCoroutine(EffectRoutine());
    }

    IEnumerator EffectRoutine()
    {
        float time = 0f;

        while (time < 0.15f)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.one * 1.1f;
            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    public void ShowInteractUI(bool show, string buttonType)
    {
        if (interactUI == null) return;

        interactUI.SetActive(show);

        if (!show)
        {
            HideAllIcons();
            return;
        }

        HideAllIcons();

        switch (buttonType)
        {
            case "Triangle":
                triangleIcon.gameObject.SetActive(true);
                currentIcon = triangleIcon;
                break;

            case "Circle":
                circleIcon.gameObject.SetActive(true);
                currentIcon = circleIcon;
                break;

            case "Square":
                squareIcon.gameObject.SetActive(true);
                currentIcon = squareIcon;
                break;

            case "Cross":
                crossIcon.gameObject.SetActive(true);
                currentIcon = crossIcon;
                break;
        }
    }

    void HideAllIcons()
    {
        triangleIcon.gameObject.SetActive(false);
        circleIcon.gameObject.SetActive(false);
        squareIcon.gameObject.SetActive(false);
        crossIcon.gameObject.SetActive(false);

        currentIcon = null;
    }

    bool IsNearAnyInteraction()
    {
        ColorStation[] stations = FindObjectsOfType<ColorStation>();
        ArcadeMachine[] machines = FindObjectsOfType<ArcadeMachine>();

        foreach (var s in stations)
        {
            if (Vector2.Distance(transform.position, s.transform.position) < s.interactionDistance)
                return true;
        }

        foreach (var m in machines)
        {
            if (Vector2.Distance(transform.position, m.transform.position) < m.interactionDistance)
                return true;
        }

        return false;
    }
}