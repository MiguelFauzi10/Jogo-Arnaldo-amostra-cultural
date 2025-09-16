using UnityEngine;

public class mover_pato : MonoBehaviour
{
    public SpriteRenderer sr;

    public Transform currentTarget;
    public Transform TargetC;
    public Transform TargetD;

    public float speed = 2f;
    public float switchDistance = 0.1f; // Distância mínima para trocar de alvo

    void Start()
    {
        currentTarget = TargetC;
    }

    void Update()
    {
        // Move até o alvo
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        // Troca de alvo quando chega perto o suficiente
        if (Vector2.Distance(transform.position, currentTarget.position) < switchDistance)
        {
            currentTarget = (currentTarget == TargetC) ? TargetD : TargetC;
        }
    }
}
