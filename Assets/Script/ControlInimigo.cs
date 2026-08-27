using System.Collections;
using UnityEngine;

public class ControlInimigo : MonoBehaviour
{
    [SerializeField] Material[] _materialCor;
    MeshRenderer _meshInimigo;
    [SerializeField] GameObject _hitInimigo;
    void Start()
    {
        _meshInimigo=GetComponent<MeshRenderer>();

        Material[] materiais = _meshInimigo.materials;
        _materialCor[1] = materiais[0];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MudarCor()
    {
        Material[] materiais = _meshInimigo.materials;
        materiais[0] = _materialCor[0];
        _meshInimigo.materials = materiais;
        Invoke("VoltarCor", 1);
    }
    public void VoltarCor()
    {
        _hitInimigo.SetActive(true);
        Material[] materiais = _meshInimigo.materials;
        materiais[0] = _materialCor[1];
        _meshInimigo.materials = materiais;
    }

    
    }
