using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [System.Serializable]
    public class ScoreEventDefinition
    {
        public string eventId;
        public string displayName;
        public int basePoints;
        public float multiplierBonus;
        public int maxPerBatch = 0;
    }

    private class ActiveBatchEntry
    {
        public ScoreEventDefinition definition;
        public int count;
    }

    [Header("Scoreboards")]
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI styleFeedText;

    [Header("Style meter settings")]
    public float cashOutDelay = 3.0f;

    public List<ScoreEventDefinition> scoreDefinitions = new List<ScoreEventDefinition>()
    {
        new ScoreEventDefinition { eventId = "WallHit", displayName = "WALL HIT", basePoints = 2, multiplierBonus = 0f, maxPerBatch = 5 },
        new ScoreEventDefinition { eventId = "BallHit", displayName = "BALL HIT", basePoints = 2, multiplierBonus = 0f, maxPerBatch = 5 },
        new ScoreEventDefinition { eventId = "BallPocketed", displayName = "BALL POCKETED", basePoints = 10, multiplierBonus = 1f, maxPerBatch = 0 }
    };

    private int totalScore = 0;
    private float currentMultiplier = 1f;
    private float lastEventTime = -1f;
    private bool hasActiveBatch = false;

    private Dictionary<string, ScoreEventDefinition> definitionLookup = new Dictionary<string, ScoreEventDefinition>();
    private List<ActiveBatchEntry> activeBatch = new List<ActiveBatchEntry>();

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        foreach (var def in scoreDefinitions)
        {
            definitionLookup[def.eventId] = def;
        }
    }

    private void Start()
    {
        UpdateTotalUI();
        ClearFeedUI();
    }

    private void Update()
    {
        if (hasActiveBatch && Time.time - lastEventTime >= cashOutDelay)
        {
            CashOutBatch();
        }
    }

    public void TriggerScore(string eventId)
    {
        if (!definitionLookup.TryGetValue(eventId, out ScoreEventDefinition def))
        {
            Debug.LogWarning($"ScoreManager: Unknown eventId '{eventId}'");
            return;
        }
        
        ActiveBatchEntry existingEntry = activeBatch.Find(e => e.definition.eventId == eventId);

        if (existingEntry != null)
        {
            if (def.maxPerBatch > 0 && existingEntry.count >= def.maxPerBatch)
            {
                return; 
            }
            existingEntry.count++;
        }
        else
        {
            activeBatch.Add(new ActiveBatchEntry { definition = def, count = 1 });
        }

        currentMultiplier += def.multiplierBonus;
        lastEventTime = Time.time;
        hasActiveBatch = true;

        UpdateFeedUI();
    }

    private void CashOutBatch()
    {
        int rawBatchPoints = 0;
        foreach (var entry in activeBatch)
        {
            rawBatchPoints += entry.definition.basePoints * entry.count;
        }

        int finalBatchScore = Mathf.RoundToInt(rawBatchPoints * currentMultiplier);
        totalScore += finalBatchScore;

        activeBatch.Clear();
        currentMultiplier = 1f;
        hasActiveBatch = false;

        UpdateTotalUI();
        ClearFeedUI();
    }

    private void UpdateFeedUI()
    {
        if (styleFeedText == null) return;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (var entry in activeBatch)
        {
            int linePoints = entry.definition.basePoints * entry.count;
            string countTag = entry.count > 1 ? $" x{entry.count}" : "";
            sb.AppendLine($"+ {entry.definition.displayName}{countTag} - {linePoints}");
        }

        sb.AppendLine($"<b>x{currentMultiplier:0.#} MULT</b>");
        styleFeedText.text = sb.ToString();
    }

    private void UpdateTotalUI()
    {
        if (totalScoreText != null)
        {
            totalScoreText.text = $"TOTAL: {totalScore}";
        }
    }

    private void ClearFeedUI()
    {
        if (styleFeedText != null)
        {
            styleFeedText.text = "";
        }
    }
}