using UnityEngine;

public class LaserScript : MonoBehaviour
{
    // Kéo 2 GameObject con (Visuals_On, Visuals_Off) vào đây
    public GameObject laserOnVisuals;
    public GameObject laserOffVisuals;

    public float toggleInterval = 0.5f;
    public float rotationSpeed = 0.0f;
    
    private bool isLaserOn = true;
    private float timeUntilNextToggle;
    private Collider2D laserCollider;
    
    void Start()
    {
        timeUntilNextToggle = toggleInterval;
        laserCollider = gameObject.GetComponent<Collider2D>();

        // Thiết lập trạng thái ban đầu (laser đang bật)
        laserOnVisuals.SetActive(true);
        laserOffVisuals.SetActive(false);
    }
    
    void Update()
    {
        timeUntilNextToggle -= Time.deltaTime; 

        if (timeUntilNextToggle <= 0)
        {
            // Đảo trạng thái
            isLaserOn = !isLaserOn;
            
            // Bật/tắt collider
            laserCollider.enabled = isLaserOn;
            
            // Bật/tắt hình ảnh tương ứng
            // Đây là thay đổi chính:
            laserOnVisuals.SetActive(isLaserOn);
        
            // Khi isLaserOn là true, !isLaserOn là false (tắt hình off)
            // Khi isLaserOn là false, !isLaserOn là true (bật hình off)
            laserOffVisuals.SetActive(!isLaserOn); 
            
            timeUntilNextToggle = toggleInterval;
        }
        
        transform.RotateAround(transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);



    }
}