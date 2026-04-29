using UnityEngine;
using TMPro;

public class ScoutIcon : MapIcon
{
    public Scout scout;
    public int scoutID;
    public TMP_Text iconLabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();
        scoutID = scout.scoutID;
        iconLabel.text = scoutID.ToString();
        objectToTrack = scout.gameObject;
    }
}
