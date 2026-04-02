using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class PlayerController : MonoBehaviour
{
    private float elapsedTime=0f;
    
    private float score = 0f;

    public float scoreMultiplier = 10f;

    public float thrustForce = 1f;

    Rigidbody2D rb;

    public float maxSpeed=5f;

    public UIDocument uiDocument;

    private Label scoreText;

    private Label highScoreText;

    private int highScore = 0;

    private Button RestartButton;

    private Button PlayButton;

    public GameObject explosionEffect;

   
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScore");

             

        //load saved Highscore
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score:" + highScore;

        PlayButton = uiDocument.rootVisualElement.Q<Button>("PlayButton");
        PlayButton.style.display = DisplayStyle.None;
        PlayButton.clicked += ReloadScene;

        RestartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        RestartButton.style.display = DisplayStyle.None;
        RestartButton.clicked += ReloadScene;

      

       

    }

    // Update is called once per frame
    void Update()
    {
        
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            // Debug.Log("Score:" + score);
            scoreText.text = "Score:" + score;

            //update High score
            if (score > highScore)
            {
                highScore = (int)score;
                highScoreText.text = "High Score:" + highScore;
            }
        

        if (Mouse.current.leftButton.isPressed)
        {
            //calculate mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);         
            Vector2 direction = (mousePos - transform.position).normalized;
          
            
            //Move player in direction of mouse
            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
    }

        void OnCollisionEnter2D(Collision2D collision)
        {
        
        //save high score
        PlayerPrefs.SetInt("HighScore", highScore);



        Destroy(gameObject);
            Instantiate(explosionEffect, transform.position, transform.rotation);
            PlayButton.style.display = DisplayStyle.Flex;
            RestartButton.style.display = DisplayStyle.Flex;
            

    }
        
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
}
