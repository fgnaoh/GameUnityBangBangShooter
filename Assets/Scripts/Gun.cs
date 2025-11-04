using TMPro;
using UnityEngine;

public class Gun : MonoBehaviour
{
    private float rotateOffSet = 180f;
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private float shotDelay;
    private float nextShot;
    [SerializeField] private int maxAmmo = 24;
    public int currentAmmo;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private AudioManager audioManager;
    void Start()
    {// số lượng đạn hiên tại bằng số lượng đạn tối đa có thể bắn
        currentAmmo = maxAmmo;
        UpdateAmmoText();   
    }

    // Update is called once per frame
    void Update()
    {
        RotateGun();
        Shoot();
        ReLoad();
    }
    void RotateGun()
    {
        // điều khiển khẩu súng theo con trỏ chuột
        if (Input.mousePosition.x <0 || Input.mousePosition.x > Screen.width || Input.mousePosition.y <0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }
        Vector3 displaceMent = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        float angle = Mathf.Atan2(displaceMent.y, displaceMent.x)*Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,angle + rotateOffSet);
        // lật khẩu súng theo trục y
        if (angle < -90 || angle > 90)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }
    void Shoot()
    {
        //ktra xem có ấn chuột trái hay không , số đạn > 0, thời gian có lớn hơn thời gian băn tiếp hay không
        if(Input.GetMouseButtonDown(0) && currentAmmo > 0 && Time.time > nextShot)
        {
            nextShot = Time.time + shotDelay;
            Instantiate(bulletPrefabs, firePos.position, firePos.rotation);//sinh ra 1 viên đạn và phải nhớ trừ đi 1 viên
            currentAmmo --;
            UpdateAmmoText();
            audioManager.PlayShootSound();
        }
    }
    void ReLoad()
    {
        //ktra xem  ấn chuột phải hay không và số lượng đạn nhỏ hơn max không
        if (Input.GetMouseButtonDown(1) && currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            UpdateAmmoText();
            audioManager.PlayReloadSound();
        }
    }
    private void UpdateAmmoText()
    {
        if(ammoText != null)
        {
            if (currentAmmo>0)
            {
                ammoText.text = currentAmmo.ToString();
            }
            else
            {
                ammoText.text="Empty";
            }
        }
    }
}
