using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    // Start is called before the first frame update
    private float Health;
    private float lerpTimer;
    [Header("healthBar")]
    public float MaxHealth = 100f;
    public float ChipSpeed = 2f;
    public Image FrontHealth;
    public Image BackHealth;

    [Header("Damage Overlay")]
    public Image overlay;
    public float duration;
    public float FadeSpeed;


    private float DurationTimer;
    void Start()
    {
        Health = MaxHealth;
        overlay.color = new Color(overlay.color.r,overlay.color.g,overlay.color.b,0);
    }

    // Update is called once per frame
    void Update()
    {
        Health = Mathf.Clamp(Health,0,MaxHealth);
        UpdateHealthBar();
        if(overlay.color.a > 0){
            if(Health < 30){
                return;}
            DurationTimer += Time.deltaTime;
            if(DurationTimer > duration){
                float tempAlpha = overlay.color.a;
                tempAlpha -= Time.deltaTime * FadeSpeed;
                overlay.color = new Color(overlay.color.r,overlay.color.g,overlay.color.b,tempAlpha);
            }
        }
        
    }

    public void UpdateHealthBar(){
        float FillF = FrontHealth.fillAmount;
        float FillB = BackHealth.fillAmount;
        float hFraction = Health / MaxHealth;
        if(FillB > hFraction){
            FrontHealth.fillAmount = hFraction;
            BackHealth.color = Color.red;
            lerpTimer += Time.deltaTime;
            float PercentComplete = lerpTimer / ChipSpeed;
            PercentComplete = PercentComplete * PercentComplete;
            BackHealth.fillAmount = Mathf.Lerp(FillB,hFraction,PercentComplete);
        }
        if(FillF < hFraction){
            BackHealth.fillAmount = hFraction;
            BackHealth.color = Color.green;
            lerpTimer += Time.deltaTime;
            float PercentComplete = lerpTimer / ChipSpeed;
            PercentComplete = PercentComplete * PercentComplete;
            FrontHealth.fillAmount = Mathf.Lerp(FillF,hFraction,PercentComplete);
        }
    }
    public void TakeDamage(float Damage){
        Health -= Damage;
        lerpTimer = 0f;
        DurationTimer = 0;
        overlay.color = new Color(overlay.color.r,overlay.color.g,overlay.color.b,0.4f);
    }
    public void RestoreHealth(float healAmount){
        Health += healAmount;
        lerpTimer = 0f;
    }

    void OnTriggerEnter(Collider collision){
        if(collision.CompareTag("enemy")){
            TakeDamage(20);
        }
    }
}
