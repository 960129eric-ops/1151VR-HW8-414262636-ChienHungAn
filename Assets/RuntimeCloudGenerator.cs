using UnityEngine;

public class RuntimeCloudGenerator : MonoBehaviour
{
    public GameObject cloudPrefab;
    public int cloudCount = 12;
    public float startY = -1.5f;
    public float minStepY = 1.65f;
    public float maxStepY = 2.15f;
    public float minX = -3.8f;
    public float maxX = 3.8f;
    public float minHorizontalGap = 2.2f;
    public float goalOffsetY = 1.2f;

    void Start()
    {
        if (cloudPrefab == null) return;

        float currentY = startY;
        float prevX = 0f;
        int dir = 1;
        Vector3 lastCloudPos = new Vector3(0f, startY, 0f);

        for (int i = 0; i < cloudCount; i++)
        {
            float x = 0f;
            if (i > 0)
            {
                dir = (prevX > 1.2f) ? -1 : (prevX < -1.2f) ? 1 : ((Random.value < 0.5f) ? -1 : 1);
                float offset = Random.Range(minHorizontalGap, 3.6f);
                x = Mathf.Clamp(prevX + dir * offset, minX, maxX);

                if (Mathf.Abs(x - prevX) < minHorizontalGap * 0.75f)
                {
                    x = (prevX >= 0f) ? Mathf.Max(minX, prevX - minHorizontalGap) : Mathf.Min(maxX, prevX + minHorizontalGap);
                }
            }

            Vector3 pos = new Vector3(x, currentY, 0f);
            Instantiate(cloudPrefab, pos, Quaternion.identity, transform);
            lastCloudPos = pos;

            prevX = x;
            currentY += Random.Range(minStepY, maxStepY);
        }

        SpawnGoal(lastCloudPos);
    }

    void SpawnGoal(Vector3 topCloudPos)
    {
        GameObject goal = new GameObject("Goal");
        goal.transform.SetParent(transform);
        goal.transform.position = topCloudPos + new Vector3(0f, goalOffsetY, 0f);

        SpriteRenderer sr = goal.AddComponent<SpriteRenderer>();
        Texture2D tex = Texture2D.whiteTexture;
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        sr.color = Color.yellow;
        sr.sortingOrder = 10;
        goal.transform.localScale = new Vector3(1.2f, 1.2f, 1f);

        Rigidbody2D rb = goal.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col2D = goal.AddComponent<BoxCollider2D>();
        col2D.isTrigger = true;

        goal.AddComponent<GoalTrigger>();
    }
}