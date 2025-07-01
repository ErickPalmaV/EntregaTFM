using TMPro;
using UnityEngine;

public class UIFeedbackItem : MonoBehaviour
{
    [SerializeField]
    private int value;

    public int Value { get => value; set => this.value = value; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetValue();
        Destroy(this.gameObject, 2f);
    }

    private void Update()
    {
        transform.forward = Camera.main.transform.forward;
    }

    private void SetValue()
    {
        GetComponentInChildren<TMP_Text>().text = value.ToString();
    }
}
