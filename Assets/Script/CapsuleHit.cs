using UnityEngine;
using UnityEngine.UIElements;

public class CapsuleHit : MonoBehaviour
{
    [Header("Capsule Hit")]
    public float raio = 0.5f;
    public float altura = 2f;
    public float distancia = 1f;

    [Header("Detecção")]
    public LayerMask layerMask;

    [Header("Debug")]
    public Color gizmoCor = Color.red;

    private bool jaAcertou = false;

    [SerializeField] ControlInimigo _controlInimigo;
    private void Start()
    {
        _controlInimigo= transform.parent.GetComponent<ControlInimigo>();
    }

    void Update()
    {
        //if (jaAcertou)
        //    return;

        Detectar();
    }

    void Detectar()
    {
        Vector3 centro = transform.position;

        // Cápsula vertical
        Vector3 ponto1 = centro + transform.up * (altura / 2f - raio);
        Vector3 ponto2 = centro - transform.up * (altura / 2f - raio);

        RaycastHit[] hits = Physics.CapsuleCastAll(
            ponto1,
            ponto2,
            raio,
            transform.forward,
            distancia,
            layerMask,
            QueryTriggerInteraction.Collide
        );

        foreach (RaycastHit hit in hits)
        {
            // Ignora objetos do próprio personagem
            if (hit.collider.transform.root == transform.root)
                continue;

            Debug.Log("CAPSULE HIT: " + hit.collider.name);

            //jaAcertou = true;
            _controlInimigo.MudarCor();
            // Desativa o sensor
            gameObject.SetActive(false);

            break;
        }
    }

    private void OnDrawGizmos()
    {
        float r = Mathf.Max(0.01f, raio);
        float h = Mathf.Max(altura, r * 2f);

        Vector3 centro = transform.position;

        Vector3 ponto1 =
            centro + transform.up * (h / 2f - r);

        Vector3 ponto2 =
            centro - transform.up * (h / 2f - r);

        Gizmos.color = gizmoCor;

        // Cápsula inicial
        Gizmos.DrawWireSphere(ponto1, r);
        Gizmos.DrawWireSphere(ponto2, r);

        // Corpo da cápsula
        Vector3 lado = transform.right * r;
        Vector3 frente = transform.forward * r;

        Gizmos.DrawLine(ponto1 + lado, ponto2 + lado);
        Gizmos.DrawLine(ponto1 - lado, ponto2 - lado);
        Gizmos.DrawLine(ponto1 + frente, ponto2 + frente);
        Gizmos.DrawLine(ponto1 - frente, ponto2 - frente);

        // Direção do CapsuleCast
        Gizmos.DrawLine(
            centro,
            centro + transform.forward * distancia
        );
    }
}