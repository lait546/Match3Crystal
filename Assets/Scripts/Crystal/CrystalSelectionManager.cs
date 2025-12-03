using System.Collections.Generic;
using UnityEngine;

public class CrystalSelectionManager : MonoBehaviour
{
    private static CrystalSelectionManager instance;

    private List<ICrystal> highlightedCrystals = new List<ICrystal>();
    private ICrystal selectedCrystal = null;

    public static CrystalSelectionManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<CrystalSelectionManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("CrystalSelectionManager");
                    instance = go.AddComponent<CrystalSelectionManager>();
                }
            }
            return instance;
        }
    }

    public void SelectCrystal(ICrystal crystal)
    {
        if (selectedCrystal != null && selectedCrystal != crystal)
        {
            selectedCrystal.SetSelected(false);
        }

        crystal.SetSelected(true);
        selectedCrystal = crystal;
    }

    public void DeselectCrystal()
    {
        if (selectedCrystal != null)
        {
            selectedCrystal.SetSelected(false);
            selectedCrystal = null;
        }
    }

    public void HighlightCrystal(ICrystal crystal, bool highlight)
    {
        if (highlight)
        {
            if (!highlightedCrystals.Contains(crystal))
            {
                crystal.SetHighlighted(true);
                highlightedCrystals.Add(crystal);
            }
        }
        else
        {
            if (highlightedCrystals.Contains(crystal))
            {
                crystal.SetHighlighted(false);
                highlightedCrystals.Remove(crystal);
            }
        }
    }

    public void ClearAllHighlights()
    {
        foreach (var crystal in highlightedCrystals)
        {
            crystal.SetHighlighted(false);
        }
        highlightedCrystals.Clear();
    }

    public void ResetAllVisuals()
    {
        DeselectCrystal();
        ClearAllHighlights();
    }

    public bool HasSelectedCrystal()
    {
        return selectedCrystal != null;
    }

    public ICrystal GetSelectedCrystal()
    {
        return selectedCrystal;
    }
}