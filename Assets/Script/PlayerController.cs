using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Tooltip("歩きスピード")]
    public float walkSpeed = 3.0f;  // 歩きスピード
    [Tooltip("走るスピード")]
    public float runSpeed = 7.0f;   // 走る速度
    [Tooltip("回転速度")]
    public float turnSpeed = 720;   // 回転速度

    private Animator anim;
    private string currentState;// 現在再生中のアニメーション名を記憶

    // メインカメラの向きを取得するための変数
    private Transform mainCameraTransform;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();

        // ゲーム開始時にメインカメラの情報を取得しておく
        mainCameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 入力の取得(WASDキーや矢印キー)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // 入力方向のベクトルを作成
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.magnitude >= 0.1f)
        {

            // カメラが向いている「前」と「右」の方向を取得
            Vector3 camForward = mainCameraTransform.forward;
            Vector3 camRight = mainCameraTransform.right;

            // 上下(Y軸)の傾きを無視する
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            // カメラの向きを基準にして、実際の移動方向を決定する
            Vector3 direction = camForward * inputDir.z + camRight * inputDir.x;

            //  左Shiftキーを推しているかどうか判断
            bool isRunning = Input.GetKey(KeyCode.LeftShift);

            // 走っていれば runSpeed、歩いていれば walkSpeed を現在のスピードにする
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // 移動処理：現在の位置に入力方向 × 速度 ×　フレーム時間を加算
            transform.position += direction * currentSpeed * Time.deltaTime;

            // 回転処理：進んでいる方向を向かせる
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            if (isRunning)
            {
                // 走るアニメーションへ変更
                ChangeAnimation("Run");
            }
            else
            {
                // 歩くアニメーションへ変更
                ChangeAnimation("Walk");
            }
        }
        else
        {
            // 入力がない時は待機アニメーションへ変更
            ChangeAnimation("Idle");
        }
    }

    // Animatorの矢印を使わずにアニメーションを切り替える
    void ChangeAnimation(string newState)
    {
        // 既にそのアニメーションを再生中なら、何もしない
        if (currentState == newState) return;

        // 指定したアニメーションへ、0.1秒かけて滑らかに移行する
        anim.CrossFade(newState, 0.1f);

        // 現在の状態を更新
        currentState = newState;
    }
}
