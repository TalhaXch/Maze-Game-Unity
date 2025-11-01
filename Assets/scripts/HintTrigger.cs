using UnityEngine;

// Attach to a hidden cube (isTrigger) placed on a path. Set isOpenPath in inspector to indicate whether path leads to an exit.
// When player triggers, a hint is shown (Debug.Log and optional UI Text if a Canvas/Text is present with tag "HintText").
public class HintTrigger : MonoBehaviour
{
    [Tooltip("Set true if the path this trigger sits on is open (leads to exit). If false it's a dead end.")]
    public bool isOpenPath = false;

    void Start()
    {
        // ensure trigger collider
        var col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ShowHint();
            // optionally disable after first use
            // gameObject.SetActive(false);
        }
    }

    void ShowHint()
    {
        string msg = isOpenPath ? "Hint: This path is OPEN!" : "Hint: This path is a DEAD END.";
        Debug.Log(msg);

        // Try to find a UI Text with tag "HintText" (optional). If found, set its text.
        var hintTextObj = GameObject.FindWithTag("HintText");
        if (hintTextObj != null)
        {
            var text = hintTextObj.GetComponent<UnityEngine.UI.Text>();
            if (text != null)
            {
                text.text = msg;
                // clear after a few seconds
                hintTextObj.GetComponent<MonoBehaviour>().StartCoroutine(ClearTextAfter(text, 4f));
            }
        }
    }

    System.Collections.IEnumerator ClearTextAfter(UnityEngine.UI.Text t, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (t != null) t.text = "";
    }
}
