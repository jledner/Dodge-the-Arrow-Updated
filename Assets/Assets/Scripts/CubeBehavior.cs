using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;
using static UnityEngine.GraphicsBuffer;

public class CubeBehavior : MonoBehaviour
{
    public float moveSpeed = 2f;
    private float originalMoveSpeed;
    public Color closeColor = Color.red;
    public Color farColor = Color.gray;
    public ARFaceManager faceManager;

    private Transform cameraTransform;
    private Vector3 currentDirection;
    private bool followCamera = true;
    public Vector3 startingPosition;
    private float previousDistance = float.MaxValue;

    public GameObject gameOver;
    public GameObject score;

    // Define the range for the X, Y, and Z coordinates
    public float minX = -.3f;
    public float maxX = .3f;
    public float minY = -.3f;
    public float maxY = .3f;
    public float minZ = -.3f;
    public float maxZ = .3f;

    // Create counter to count the points
    private float counter = 0;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        currentDirection = transform.forward;
        startingPosition = transform.position;
        transform.position = cameraTransform.position + (cameraTransform.forward * 5f);
        originalMoveSpeed = moveSpeed;
        
    }

    void Update()
    {
#if !UNITY_EDITOR

        if (faceManager == null || faceManager.subsystem == null)
        {
            Debug.Log("AR face tracking not available.");
            return;
        }

        var faces = faceManager.trackables;

        if (faces.count == 0)
        {
            Debug.Log("No face detected.");
            return;
        }

        ARFace face = null;
        foreach (var f in faces)
        {
            if (f.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
            {
                face = f;
                break;
            }
        }

        if (face == null)
        {
            Debug.Log("No face tracking.");
            return;
        }
        Transform faceTransform = face.transform;
        //faceTransform.tag = "Face";
        //if(faceTransform.gameObject.GetComponent<BoxCollider>() == null){
        //    faceTransform.gameObject.AddComponent<BoxCollider>();
        //    faceTransform.gameObject.AddComponent<Rigidbody>();
        //}

#else
        Transform faceTransform = cameraTransform;
#endif



        float distance = Vector3.Distance(transform.position, faceTransform.position);
        transform.LookAt(faceTransform.transform.position);
        transform.Rotate(-90f, 0f, 0f);

        print("Previous Distance " + previousDistance + " current " + distance);
        // moving toward
        if (previousDistance > distance)
        {
            print("moving toward");
            // far
            if (distance > 3f)
            {
                print("far away");
                // chase
                currentDirection = (faceTransform.position - transform.position).normalized;
                transform.position += currentDirection * moveSpeed * Time.deltaTime;
                GetComponent<Renderer>().material.color = farColor;
                GetComponentInChildren<Renderer>().material.color = farColor;
                Debug.Log("Chasing");
            }
            // close 
            else
            {
                print("moving toward close");
                transform.position += currentDirection * moveSpeed * Time.deltaTime;
                GetComponent<Renderer>().material.color = closeColor;
                GetComponentInChildren<Renderer>().material.color = closeColor;
                Debug.Log("Continuing");
            }
            previousDistance = distance;
        }
        // moving away

        else
        {
            previousDistance = distance;
            transform.position += currentDirection * moveSpeed * Time.deltaTime;
            print("moving away");
            // far
            if (distance > 1f)
            {
                print("moving away far");


                // Generate random values for the X, Y, and Z coordinates
                float randomX = Random.Range(minX, maxX);
                float randomY = Random.Range(minY, maxY);
                float randomZ = Random.Range(minZ, maxZ);

                // reset position
                transform.position = cameraTransform.position + (cameraTransform.forward * 5f) + new Vector3(randomX, randomY, randomZ);
                Debug.Log("Resetting");

                // Increase score
                counter++;
                score.GetComponent<TextMeshProUGUI>().text = "Score: " + counter;

                // Reset previous distance
                previousDistance = float.MaxValue;

                // Increase difficulty
                if (counter != 0) 
                    moveSpeed = originalMoveSpeed + counter * .3f;
            }

        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target"))
        {
            gameOver.SetActive(true);
            counter = 0;
            previousDistance = float.MaxValue;
            score.SetActive(false);
        }
    }
}