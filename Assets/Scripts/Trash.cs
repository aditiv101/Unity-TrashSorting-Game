using UnityEngine;

// Enum shared across scripts
public enum TrashType { Organic, Metal, EWaste }

public class Trash : MonoBehaviour
{
    public TrashType trashType; // Assign in Inspector per prefab
}
