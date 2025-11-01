using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject[] cubes;
    public float speed = 3f;
    private int activeCubeIndex = -1;

    void Update()
    {
        // Esli najat probel - perekluchaemsya na sleduyuschiy kub
        if (Input.GetKeyDown(KeyCode.Space))
        {
            activeCubeIndex++;
            if (activeCubeIndex >= cubes.Length)
                activeCubeIndex = 0;
            Debug.Log("Aktivnyy kub: " + cubes[activeCubeIndex].name);
        }

        // Esli najat TAB - vklyuchaetsya rezhim upravleniya vsemi kubami
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            activeCubeIndex = -1;
            Debug.Log("Rezhim: upravlenie vsemi kubami");
        }

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector3 movementVector = new Vector3(moveHorizontal, 0, moveVertical);

        if (activeCubeIndex == -1)
        {
            for (int i = 0; i < cubes.Length; i++)
            {
                MoveCube(cubes[i], movementVector);
            }
        }
        else
        {
            MoveCube(cubes[activeCubeIndex], movementVector);
        }
    }

    void MoveCube(GameObject cube, Vector3 direction)
    {
        Vector3 newPosition = cube.transform.position + direction * speed * Time.deltaTime;

        newPosition.x = Mathf.Clamp(newPosition.x, -5f, 5f);
        newPosition.z = Mathf.Clamp(newPosition.z, -5f, 5f);

        cube.transform.position = newPosition;
    }
}
