using UnityEngine;

public class AnimalButtonSpawner : MonoBehaviour
{
    public GameObject[] animalPrefabs;      // Assign in Inspector: Chicken, Deer, Dog, etc.
    public AudioClip[] animalSounds;        // Assign in Inspector: Chicken, Deer, Dog, etc.
    public AudioSource audioSource;         // Assign in Inspector
    public Transform spawnPoint;            // Assign in Inspector

    // Call this from button and pass the animal index (0 for chicken, 1 for deer, etc.)
    public void SpawnAnimalAndPlaySound(int animalIndex)
    {
        // Destroy any previously spawned animals with the "Animal" tag so only one appears
        foreach (var animal in GameObject.FindGameObjectsWithTag("Animal"))
        {
            Destroy(animal);
        }

        if (animalPrefabs[animalIndex] != null && spawnPoint != null)
        {
            // Rotate so that the animal faces the camera (180° flip on Y axis)
            Quaternion facing = Quaternion.Euler(0, 180, 0) * Camera.main.transform.rotation;
            GameObject animal = Instantiate(animalPrefabs[animalIndex], spawnPoint.position, facing);

            // Important: set the tag so clean-up works every time
            animal.tag = "Animal";
        }
        if (audioSource != null && animalSounds[animalIndex] != null)
        {
            audioSource.clip = animalSounds[animalIndex];
            audioSource.Play();
        }
    }
}
