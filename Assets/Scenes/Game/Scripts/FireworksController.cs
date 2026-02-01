using UnityEngine;


public class FireworksController : MonoBehaviour
{
    public ParticleSystem FireworksPrefab; // Reference to the Particle System prefab


    private void Start()
    {
        // Start launching fireworks.
        InvokeRepeating("LaunchFireworks", 1f, 2f); // Launch every 2 seconds

    }   // Start()


    private void LaunchFireworks()
    {
        // Instantiate the particle system.
        ParticleSystem fireworks = Instantiate(FireworksPrefab, new Vector3(Random.Range(-5, 5), 0, Random.Range(-5, 5)), Quaternion.identity);

        // Modify the particle system properties for multicolor effect.
        ParticleSystem.MainModule mainModule = fireworks.main;

        mainModule.startSpeed      = Random.Range(5f, 10f);    // Speed of fireworks
        mainModule.startSize       = Random.Range(0.5f, 1.5f); // Size of the particles
        mainModule.startLifetime   = 2f;                       // Duration before disappearing
        mainModule.gravityModifier = -0.5f;                    // Simulate upward movement

        // Add random color gradients to simulate multicolor fireworks.
        ParticleSystem.ColorOverLifetimeModule colorModule = fireworks.colorOverLifetime;
        
        colorModule.enabled = true;
        Gradient gradient   = new Gradient();
        
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(RandomColor(), 0.0f),
                new GradientColorKey(RandomColor(), 0.5f),
                new GradientColorKey(RandomColor(), 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.5f, 0.5f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );
    
        colorModule.color = new ParticleSystem.MinMaxGradient(gradient);

        // Launch the fireworks!
        fireworks.Play();

        // Destroy the particle system after it's done.
        Destroy(fireworks.gameObject, mainModule.startLifetime.constant + 1f);
    
    }   // LaunchFireworks()


    // Helper function to generate a random color.
    private Color RandomColor()
    {
        return new Color(Random.value, Random.value, Random.value);

    }   // RandomColor()


}   // class FireworksController
