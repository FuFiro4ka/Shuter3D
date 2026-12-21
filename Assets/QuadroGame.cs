using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class QuadroGame : MonoBehaviour
{
    class Quadro
    {
        public Transform body;
        public int hp = 2;
        public float speed;
    }

    class Bullet
    {
        public Transform body;
        public Vector3 velocity;
        public bool isPoop;
    }

    List<Quadro> quadros = new List<Quadro>();
    List<Bullet> bullets = new List<Bullet>();

    CharacterController player;
    Camera cam;
    float lookX, lookY;
    float boneTimer, poopTimer;
    float hp = 100;
    int score;
    int wave;

    Color brown = new Color(0.4f, 0.22f, 0.08f);
    Color pink = new Color(1f, 0.25f, 0.5f);

    void Start()
    {
        // Остров
        Shape(PrimitiveType.Cube, new Vector3(0, -2, 0), new Vector3(300, 1, 300), Color.blue, null);
        Shape(PrimitiveType.Cube, new Vector3(0, -0.6f, 0), new Vector3(50, 1, 50), Color.yellow, null);
        Shape(PrimitiveType.Cube, new Vector3(0, -0.5f, 0), new Vector3(42, 1, 42), new Color(0.3f, 0.7f, 0.3f), null);

        // Деревья
        for (int i = 0; i < 16; i++)
        {
            float angle = i * 6.28f / 16;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * 19, 0, Mathf.Sin(angle) * 19);
            Shape(PrimitiveType.Cube, pos + Vector3.up * 1.5f, new Vector3(0.6f, 3, 0.6f), brown, null);
            Shape(PrimitiveType.Sphere, pos + Vector3.up * 3.5f, Vector3.one * 3, Color.green, null);
        }

        GameObject p = new GameObject("Player");
        p.transform.position = new Vector3(0, 1.2f, 0);
        player = p.AddComponent<CharacterController>();

        cam = Camera.main;
        cam.transform.SetParent(p.transform);
        cam.transform.localPosition = new Vector3(0, 0.6f, 0);
        cam.transform.localRotation = Quaternion.identity;

        // Косточка в руке
        Transform hand = MakeBone();
        hand.SetParent(cam.transform);
        hand.localPosition = new Vector3(0.4f, -0.3f, 0.8f);
        hand.localRotation = Quaternion.identity;

        Cursor.lockState = CursorLockMode.Locked;
    }

    Transform Shape(PrimitiveType type, Vector3 pos, Vector3 size, Color color, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        Destroy(obj.GetComponent<Collider>());
        obj.transform.SetParent(parent);
        obj.transform.localPosition = pos;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().material.color = color;
        return obj.transform;
    }

    Transform MakeBone()
    {
        Transform b = new GameObject("Bone").transform;
        Shape(PrimitiveType.Cube, Vector3.zero, new Vector3(0.1f, 0.1f, 0.5f), Color.white, b);
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Shape(PrimitiveType.Sphere, new Vector3(x * 0.07f, 0, z * 0.25f), Vector3.one * 0.17f, Color.white, b);
        return b;
    }

    Transform MakePoop()
    {
        Transform p = new GameObject("Poop").transform;
        Shape(PrimitiveType.Sphere, Vector3.zero, new Vector3(0.5f, 0.25f, 0.5f), brown, p);
        Shape(PrimitiveType.Sphere, Vector3.up * 0.15f, new Vector3(0.35f, 0.2f, 0.35f), brown, p);
        Shape(PrimitiveType.Sphere, Vector3.up * 0.28f, new Vector3(0.18f, 0.18f, 0.18f), brown, p);
        return p;
    }

    void SpawnQuadro()
    {
        Transform q = new GameObject("Quadrober").transform;
        float angle = Random.Range(0f, 6.28f);
        q.position = new Vector3(Mathf.Cos(angle) * 18, 0, Mathf.Sin(angle) * 18);

        Color suit = Random.ColorHSV(0, 1, 0.5f, 0.8f, 0.7f, 1);
        Color mask = Random.value < 0.5f ? Color.gray : new Color(1f, 0.6f, 0.2f);

        Shape(PrimitiveType.Cube, new Vector3(0, 0.75f, 0), new Vector3(0.6f, 0.5f, 1.2f), suit, q);
        for (int x = -1; x <= 1; x += 2)
        {
            Shape(PrimitiveType.Cube, new Vector3(x * 0.22f, 0.25f, 0.45f), new Vector3(0.18f, 0.55f, 0.18f), suit, q);
            Shape(PrimitiveType.Cube, new Vector3(x * 0.22f, 0.25f, -0.45f), new Vector3(0.18f, 0.55f, 0.18f), suit, q);
            Shape(PrimitiveType.Cube, new Vector3(x * 0.2f, 1.5f, 0.7f), new Vector3(0.15f, 0.3f, 0.1f), mask, q);
            Shape(PrimitiveType.Sphere, new Vector3(x * 0.13f, 1.2f, 1.03f), Vector3.one * 0.1f, Color.black, q);
        }
        Shape(PrimitiveType.Cube, new Vector3(0, 1.15f, 0.75f), Vector3.one * 0.55f, mask, q);
        Shape(PrimitiveType.Cube, new Vector3(0, 1.03f, 1.07f), new Vector3(0.25f, 0.18f, 0.15f), Color.white, q);
        Shape(PrimitiveType.Cube, new Vector3(0, 1.1f, -0.75f), new Vector3(0.14f, 0.14f, 0.6f), mask, q).localRotation = Quaternion.Euler(40, 0, 0);

        Quadro quadro = new Quadro();
        quadro.body = q;
        quadro.speed = Random.Range(2f, 3f) + wave * 0.2f;
        quadros.Add(quadro);
    }

    void Hearts(Vector3 pos)
    {
        for (int i = 0; i < 10; i++)
        {
            Transform h = new GameObject("Heart").transform;
            h.position = pos;
            Shape(PrimitiveType.Sphere, new Vector3(-0.1f, 0.1f, 0), Vector3.one * 0.28f, pink, h);
            Shape(PrimitiveType.Sphere, new Vector3(0.1f, 0.1f, 0), Vector3.one * 0.28f, pink, h);
            Shape(PrimitiveType.Cube, new Vector3(0, -0.01f, 0), new Vector3(0.2f, 0.2f, 0.15f), pink, h).localRotation = Quaternion.Euler(0, 0, 45);
            h.LookAt(cam.transform);

            Rigidbody rb = h.gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.linearVelocity = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(1f, 3f), Random.Range(-1.5f, 1.5f));
            Destroy(h.gameObject, 1.5f);
        }
    }

    void Throw(bool isPoop)
    {
        Bullet b = new Bullet();
        b.isPoop = isPoop;
        b.body = isPoop ? MakePoop() : MakeBone();
        b.body.position = cam.transform.position + cam.transform.forward;
        b.body.rotation = cam.transform.rotation;
        b.velocity = cam.transform.forward * (isPoop ? 18 : 30);
        if (isPoop) b.velocity += Vector3.up * 3;
        bullets.Add(b);
    }

    void Update()
    {
        if (hp <= 0)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // Обзор
        Vector2 mouse = Mouse.current.delta.ReadValue() * 0.1f;
        lookX += mouse.x;
        lookY = Mathf.Clamp(lookY - mouse.y, -80, 80);
        player.transform.rotation = Quaternion.Euler(0, lookX, 0);
        cam.transform.localRotation = Quaternion.Euler(lookY, 0, 0);

        // Ходьба
        Keyboard k = Keyboard.current;
        Vector3 move = Vector3.zero;
        if (k.wKey.isPressed) move += player.transform.forward;
        if (k.sKey.isPressed) move -= player.transform.forward;
        if (k.dKey.isPressed) move += player.transform.right;
        if (k.aKey.isPressed) move -= player.transform.right;
        player.Move(move.normalized * 7 * Time.deltaTime);
        Vector3 pos = player.transform.position;
        player.transform.position = new Vector3(Mathf.Clamp(pos.x, -20, 20), 1.2f, Mathf.Clamp(pos.z, -20, 20));

        // Стрельба
        boneTimer -= Time.deltaTime;
        poopTimer -= Time.deltaTime;
        if (Mouse.current.leftButton.isPressed && boneTimer <= 0)
        {
            Throw(false);
            boneTimer = 0.3f;
        }
        if (Mouse.current.rightButton.wasPressedThisFrame && poopTimer <= 0)
        {
            Throw(true);
            poopTimer = 1.5f;
        }

        // Новая волна
        if (quadros.Count == 0)
        {
            wave++;
            for (int i = 0; i < wave + 2; i++) SpawnQuadro();
        }

        MoveQuadros();
        MoveBullets();
    }

    void MoveQuadros()
    {
        Vector3 target = player.transform.position;
        target.y = 0;

        foreach (Quadro q in quadros)
        {
            Vector3 flat = new Vector3(q.body.position.x, 0, q.body.position.z);
            q.body.LookAt(new Vector3(target.x, q.body.position.y, target.z));

            if (Vector3.Distance(flat, target) > 1.5f)
                flat += (target - flat).normalized * q.speed * Time.deltaTime;
            else
                hp -= 8 * Time.deltaTime;

            flat.y = Mathf.Abs(Mathf.Sin(Time.time * 8)) * 0.3f; // прыжки
            q.body.position = flat;
        }
    }

    void MoveBullets()
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Bullet b = bullets[i];
            if (b.isPoop) b.velocity += Vector3.down * 10 * Time.deltaTime;
            else b.body.Rotate(0, 0, 720 * Time.deltaTime);
            b.body.position += b.velocity * Time.deltaTime;

            bool remove = b.body.position.y < 0 || b.body.position.magnitude > 60;

            for (int j = quadros.Count - 1; j >= 0; j--)
            {
                Quadro q = quadros[j];
                if (Vector3.Distance(b.body.position, q.body.position + Vector3.up * 0.9f) > 1) continue;

                q.hp -= b.isPoop ? 2 : 1;
                if (q.hp <= 0)
                {
                    Hearts(q.body.position + Vector3.up);
                    Destroy(q.body.gameObject);
                    quadros.RemoveAt(j);
                    score++;
                }
                remove = true;
                break;
            }

            if (remove)
            {
                Destroy(b.body.gameObject);
                bullets.RemoveAt(i);
            }
        }
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 26;
        GUI.Label(new Rect(20, 20, 600, 40), "Здоровье: " + Mathf.CeilToInt(Mathf.Max(hp, 0)));
        GUI.Label(new Rect(20, 55, 600, 40), "Волна: " + wave + "   Очки: " + score);
        GUI.Label(new Rect(20, 90, 600, 40), poopTimer > 0 ? "Какашка заряжается..." : "Какашка готова!");
        GUI.Label(new Rect(Screen.width / 2 - 8, Screen.height / 2 - 20, 40, 40), "+");

        if (hp <= 0)
            GUI.Label(new Rect(Screen.width / 2 - 180, Screen.height / 2 + 20, 500, 40), "Тебя затискали! Нажми R");
    }
}
