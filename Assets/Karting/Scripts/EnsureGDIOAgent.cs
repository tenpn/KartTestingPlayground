using System;
using gdio.unity_agent;
using UnityEngine;

class EnsureGDIOAgent : MonoBehaviour
{
    [SerializeField] private GameObject m_agent;
    
    private void Awake()
    {
        if (FindAnyObjectByType<GDIOAgent>() == null)
        {
            Instantiate(m_agent);
        }
    }
}