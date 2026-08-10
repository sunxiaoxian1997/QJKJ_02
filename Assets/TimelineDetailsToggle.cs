using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class TimelineDetailsToggle : MonoBehaviour
{
    [SerializeField] private Sprite showDetailsIcon;
    [SerializeField] private Sprite hideDetailsIcon;

    private GameObject[] details;
    private Button button;
    private Image icon;
    private bool detailsVisible;

    private void Awake()
    {
        icon = GetComponent<Image>();
        button = GetComponent<Button>();
        var detailRoot = GameObject.Find("show").transform;
        details = new GameObject[12];

        for (var year = 2015; year <= 2026; year++)
            details[year - 2015] = detailRoot.Find($"Image_{year}").gameObject;

        SetDetailsVisible(false);
        button.onClick.AddListener(ToggleDetails);
    }

    private void ToggleDetails()
    {
        if (detailsVisible)
            StartCoroutine(HideDetails());
        else
            SetDetailsVisible(true);
    }

    private void SetDetailsVisible(bool visible)
    {
        detailsVisible = visible;
        foreach (var detail in details)
        {
            GetCanvasGroup(detail).alpha = 1f;
            detail.SetActive(visible);
        }

        icon.sprite = visible ? hideDetailsIcon : showDetailsIcon;
    }

    private IEnumerator HideDetails()
    {
        const float fadeDuration = 0.35f;
        button.interactable = false;
        detailsVisible = false;
        icon.sprite = showDetailsIcon;

        var groups = new CanvasGroup[details.Length];
        for (var i = 0; i < details.Length; i++)
        {
            groups[i] = GetCanvasGroup(details[i]);
            groups[i].alpha = 1f;
        }

        for (var elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            var alpha = 1f - elapsed / fadeDuration;
            foreach (var group in groups)
                group.alpha = alpha;
            yield return null;
        }

        foreach (var detail in details)
        {
            detail.SetActive(false);
            GetCanvasGroup(detail).alpha = 1f;
        }

        button.interactable = true;
    }

    private static CanvasGroup GetCanvasGroup(GameObject detail)
    {
        var group = detail.GetComponent<CanvasGroup>();
        return group != null ? group : detail.AddComponent<CanvasGroup>();
    }
}
