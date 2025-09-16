using UnityEngine;

public class Mover : MonoBehaviour
{
    public SpriteRenderer sr;

    public Transform currentTarget;
    public Transform TargetA;
    public Transform TargetB;
    
    public float speed = 2f;
    public float switchDistance = 0.1f; // Distância mínima para trocar de alvo

    void Start()
    {
        currentTarget = TargetA;
    }

    void Update()
    {
        // Move até o alvo
        transform.position = Vector2.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        // Troca de alvo quando chega perto o suficiente
        if (Vector2.Distance(transform.position, currentTarget.position) < switchDistance)
        {
            currentTarget = (currentTarget == TargetA) ? TargetB : TargetA;
        }        
    }
}
