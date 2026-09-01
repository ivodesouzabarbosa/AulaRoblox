using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ControlInimigo : MonoBehaviour
{
    [SerializeField] Material[] _materialCor;
    MeshRenderer _meshInimigo;
    [SerializeField] GameObject _hitInimigo;
    NavMeshAgent _meshAgent;

    GameControl _gameControl;

    bool _checkHit;

    [Header("Recuo")]
    [SerializeField] float distanciaRecuo = 2f;
    [SerializeField] float velocidadeRecuo = 5f;
    [SerializeField] float tempoHit = 1f;

    Coroutine _coroutineHit;

    void Start()
    {
        _gameControl = Camera.main.GetComponent<GameControl>();
        _meshInimigo = GetComponent<MeshRenderer>();
        _meshAgent = GetComponent<NavMeshAgent>();

        //_meshAgent.updateRotation = false;

        Material[] materiais = _meshInimigo.materials;
        _materialCor[1] = materiais[0];
    }

    void Update()
    {
        if (!_checkHit)
        {
            _meshAgent.SetDestination(_gameControl._players[0].transform.position
            );
        }
    }

    public void MudarCor()
    {
        _checkHit = true;

        _meshAgent.isStopped = true;

        Material[] materiais = _meshInimigo.materials;
        materiais[0] = _materialCor[0];
        _meshInimigo.materials = materiais;

        if (_coroutineHit != null)
            StopCoroutine(_coroutineHit);

        _coroutineHit = StartCoroutine(Recuar());
    }

    IEnumerator Recuar()
    {
        _meshAgent.updateRotation = false;
        // Pega a posição atual
        Vector3 inicio = transform.position;

        // Calcula o ponto atrás do inimigo
        Vector3 destino = inicio - transform.forward * distanciaRecuo;

        float tempo = 0f;

        while (tempo < tempoHit)
        {
            tempo += Time.deltaTime;

            float velocidade = distanciaRecuo / tempoHit;

            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                velocidade * Time.deltaTime
            );

            yield return null;
        }

        // Finaliza o hit
        VoltarCor();
        _meshAgent.updateRotation = true;
    }

    public void VoltarCor()
    {
        _checkHit = false;

        _hitInimigo.SetActive(true);

        Material[] materiais = _meshInimigo.materials;
        materiais[0] = _materialCor[1];
        _meshInimigo.materials = materiais;

        _meshAgent.isStopped = false;

        // Atualiza imediatamente o alvo
        _meshAgent.SetDestination(
            _gameControl._players[0].transform.position
        );
    }
}