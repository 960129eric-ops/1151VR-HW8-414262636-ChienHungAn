using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    bool cleared;

    void OnTriggerEnter2D(Collider2D other)
    {
        TryClear(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryClear(collision.gameObject);
    }

    void TryClear(GameObject target)
    {
        if (cleared) return;
        if (target.name != "player" && !target.CompareTag("Player") && target.transform.root.name != "player")
            return;

        cleared = true;
        Debug.Log("通關！");

        GameObject playerObj = target.transform.root.gameObject;

        Rigidbody2D rb = playerObj.GetComponentInChildren<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        Animator anim = playerObj.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.enabled = false;
        }

        MonoBehaviour[] scripts = playerObj.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour s in scripts)
        {
            if (s != null) s.enabled = false;
        }
    }

    void OnGUI()
    {
        if (!cleared) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 48;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.yellow;

        float w = 360f;
        float h = 110f;
        GUI.Box(new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h), "通關！", style);
    }
}