using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Hız ve zıplama ayarları (Unity Editor'dan değiştirebilirsin)
    public float moveSpeed = 7f;
    public float jumpForce = 14f;
    public Transform attackRoot; // YENİ EKLENEN SATIR

    // Gerekli bileşenler
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    // Durum değişkenleri
    private bool isGrounded; // Karakter yerde mi?

    // Oyun başladığında bir kez çalışır
    void Start()
    {
        // Player objesinin üzerindeki bileşenleri bul ve değişkenlere ata
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Her kare (frame) güncellenir
    void Update()
    {
        // ----- YATAY HAREKET (A ve D tuşları) -----
        // Input.GetAxis("Horizontal") bize 'a' basınca -1, 'd' basınca 1, basmayınca 0 verir
        float moveInput = Input.GetAxis("Horizontal");
        
        // Rigidbody'nin X (yatay) hızını ayarla, Y (dikey) hızına dokunma
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);


        // ----- ANİMASYON & YÖN KONTROLÜ -----
        if (moveInput > 0f) // Sağa gidiyor
        {
            anim.SetBool("isRunning", true);
            spriteRenderer.flipX = false;
            attackRoot.localRotation = Quaternion.Euler(0, 0, 0); // YENİ EKLENEN SATIR (Yönü sıfırla - sağ)
        }
        else if (moveInput < 0f) // Sola gidiyor
        {
            anim.SetBool("isRunning", true);
            spriteRenderer.flipX = true;
            attackRoot.localRotation = Quaternion.Euler(0, 180, 0); // YENİ EKLENEN SATIR (Yönü 180 derece çevir - sol)
        }
        else // Duruyor
        {
            anim.SetBool("isRunning", false);
        }   

        
        // ----- ZIPLAMA (Space tuşu) -----
        // Eğer 'Space' tuşuna BASILDIĞI AN ve karakter 'yerdeyse'
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Rigidbody'ye yukarı doğru ani bir kuvvet (Impulse) uygula
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            isGrounded = false; // Zıpladığı için artık yerde değil
        }
    }

    // ----- YERDE Mİ KONTROLÜ -----
    // Bu fonksiyon, karakterin collider'ı başka bir collider'a DOKUNDUĞU AN çalışır
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Dokunduğumuz objenin etiketi "Ground" (Zemin) ise
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    // Bu fonksiyon, karakterin collider'ı başka bir collider'dan AYRILDIĞI AN çalışır
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Ayrıldığımız objenin etiketi "Ground" (Zemin) ise
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}