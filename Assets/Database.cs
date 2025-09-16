using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Database : MonoBehaviour
{
    public static Database instance;
    public Web web;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            web = GetComponent<Web>();
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
