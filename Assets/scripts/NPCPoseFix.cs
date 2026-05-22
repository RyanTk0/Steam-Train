using UnityEngine;

public class NPCPoseFix : MonoBehaviour
{
    private Animator animator;

    [Header("Ativar pose")]
    public bool applyPose = true;

    [Header("Braço esquerdo")]
    public Vector3 leftUpperArmRotation = new Vector3(0, 0, 70);
    public Vector3 leftLowerArmRotation = new Vector3(0, 0, 10);

    [Header("Braço direito")]
    public Vector3 rightUpperArmRotation = new Vector3(0, 0, -70);
    public Vector3 rightLowerArmRotation = new Vector3(0, 0, -10);

    [Header("Cabeça")]
    public Vector3 headRotation = new Vector3(0, 0, 0);

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator não encontrado no NPC.");
        }
    }

    void LateUpdate()
    {
        if (!applyPose || animator == null)
        {
            return;
        }

        SetBoneRotation(HumanBodyBones.LeftUpperArm, leftUpperArmRotation);
        SetBoneRotation(HumanBodyBones.LeftLowerArm, leftLowerArmRotation);

        SetBoneRotation(HumanBodyBones.RightUpperArm, rightUpperArmRotation);
        SetBoneRotation(HumanBodyBones.RightLowerArm, rightLowerArmRotation);

        SetBoneRotation(HumanBodyBones.Head, headRotation);
    }

    void SetBoneRotation(HumanBodyBones bone, Vector3 rotation)
    {
        Transform boneTransform = animator.GetBoneTransform(bone);

        if (boneTransform != null)
        {
            boneTransform.localRotation = Quaternion.Euler(rotation);
        }
    }
}