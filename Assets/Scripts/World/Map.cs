using System.Collections.Generic;
using Mechanics;
using UnityEngine;

public class Map : MonoBehaviour
{
    [SerializeField] private Transform choresParent;

    private List<Chore> chores = new();

    public IReadOnlyCollection<Chore> Chores => chores.AsReadOnly(); 

    private void Awake()
    {
        foreach(Transform child in choresParent)
        {
            if(child.TryGetComponent(out Chore character))
            {
                chores.Add(character);
            }
        }
    }
}