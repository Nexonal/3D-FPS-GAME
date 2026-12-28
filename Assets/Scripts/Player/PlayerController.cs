using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float walkSpeedMultiplier;
    [SerializeField] private float sprintSpeedMultiplier;
    [SerializeField] private float moveSpeedTransition;

    [SerializeField] private float normalHeight;
    [SerializeField] private float crouchHeight;
    [SerializeField] private Vector3 normalCenter;

    [Header("Crouch Settings")]
    [SerializeField] private float crouchSpeedMultiplier = 0.5f;

    [Header("Slide Settings")]
    [SerializeField] private float slideThreshold = 8f;
    [SerializeField] private float slideFriction = 10f;
    [SerializeField] private float slideDuration = 0.5f;

    [Header("Slope Sliding")]
    [SerializeField] private float slopeSlideThreshold = 5f;
    [SerializeField] private float slopeSlideAcceleration = 2f;
    [SerializeField] private float maxSlopeSlideSpeed = 3f;
    [SerializeField] private float slopeCheckDistance = 1.5f;

    private Vector3 slopeSlideVelocity;
    private Vector3 slopeSlideDirection;
    private float currentSlopeAngle;


    [Header("Weapon")]
    [SerializeField] private Weapons currentWeapon;

    public UnityEvent<int, int> OnAmmoChanged;
    private CharacterController characterController;
    private Vector3 move;
    private InputAction moveAction;
    private InputAction lookAction;
    private Vector2 mouseDelta;
    private float mouseSensitivity;
    private InputAction jumpAction;
    private Vector3 jumpVelocity;
    private float gravity = -9.81f;
    private float jumpHeight = 3.0f;
    private float speed;
    private float currentSpeedMultiplier;
    private InputAction runAction;
    private float cameraPitch = 0f;
    private InputAction crouchAction;
    private float originalCameraY;
    private float timer;
    private float bobbingOffset;

    private float bobFrequency = 10f; // Frequency of the bobbing effect
    private float bobAmplitude = 0.05f; // Amplitude of the bobbing effect

    private bool isSliding;
    private float slideTimer;
    private float slideSpeed;
    private Vector3 slideDirection;

    private InputAction shootAction;
    private InputAction switchWeaponAction;

    [Header("References")]
    [SerializeField] private WeaponInventory inventory;
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private CameraRecoil cameraRecoil;


    private GameObject currentWeaponObject;
    private int currentWeaponIndex = -1;

    private InputAction reloadAction;

    [Header("Player Arms")]
    [SerializeField] private GameObject weaponArm;
    private void UpdateArmVisibility()
    {
        if (weaponArm != null)
        {
            weaponArm.SetActive(currentWeapon != null);
        }
    }

    public void InvokeAmmoChanged()
    {
        if (currentWeapon == null)
            return;

        OnAmmoChanged?.Invoke(
            currentWeapon.ammoCount,
            currentWeapon.reserveAmmo
        );

        if (currentWeapon is BallGun ballGun)
        {
            gumballGunUI?.UpdateReserveAmmo(ballGun.reserveAmmo);
        }
        else if (currentWeapon is NanoGun nanoGun)
        {
            nanoGunUI?.UpdateReserveAmmo(nanoGun.reserveAmmo);
            nanoGunUI?.UpdateAmmo(nanoGun.ammoCount);
        }
        else if (currentWeapon is RocketLauncher rocketLauncher)
        {
            rocketLauncherUI?.UpdateAmmo(rocketLauncher.ammoCount);
            rocketLauncherUI?.UpdateReserveAmmo(rocketLauncher.reserveAmmo);
        }
        else if (currentWeapon is VoltGun voltGun)
        {
            voltGunUI?.UpdateAmmo(
                voltGun.ammoCount,
                voltGun.reserveAmmo
            );
        }
        else if (currentWeapon is LaserPlasmaGun laserPlasmaGun)
        {
            rayGunUI?.UpdateAmmo(
                laserPlasmaGun.ammoCount,
                laserPlasmaGun.reserveAmmo
            );
        }
        else if (currentWeapon is BlackHoleGun blackHoleGun)
        {
            blackHoleGunUI?.UpdateAmmo(
                blackHoleGun.ammoCount,
                blackHoleGun.reserveAmmo
            );
        }
    }


    private InputAction UseConsumable;
    private InputAction consumable1Action;
    private InputAction consumable2Action;
    private InputAction consumable3Action;

    [SerializeField] private ConsumablesInventory inventoryConsumables;
    [SerializeField] private Transform throwPoint;




    [Header("Input")]
    [SerializeField] private InputActionReference pingAction;

    [Header("Ping Settings")]
    [SerializeField] private float pingRadius = 20f;
    [SerializeField] private float pingDuration = 3f;

    [Header("Detection")]
    [SerializeField] private LayerMask enemyLayer;

    [Header("UI References")]
    [SerializeField] private GameObject pingPrefab;
    [SerializeField] private RectTransform pingContainer;
    private InputAction Interact;
    private VendingMachine currentVendingMachine;
    private InputAction DropWeapons;
    [Header("Drop Weapon Settings")]
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropForce = 3f;
    [SerializeField] private float dropUpwardForce = 1f;


    [SerializeField] private WeaponUI weaponUI;
    [SerializeField] private WaterBarUI waterBarUI;
    [SerializeField] private NanoGunUI nanoGunUI;
    [SerializeField] private GumBallGunUI gumballGunUI;
    [SerializeField] private RocketLauncherUI rocketLauncherUI;
    [SerializeField] private VoltGunUI voltGunUI;
    [SerializeField] private RayGunUI rayGunUI;
    [SerializeField] private BlackHoleGunUI blackHoleGunUI;

    [SerializeField] private Animator playerAnimator;

    [SerializeField] private ConsumableUI consumableUI;


    void Awake()
    {
        characterController = GetComponent<CharacterController>();


        moveAction = playerInput.actions["Movement"];
        lookAction = playerInput.actions["Look"];
        jumpAction = playerInput.actions["Jump"];
        runAction = playerInput.actions["Run"];
        crouchAction = playerInput.actions["Crouch"];
        shootAction = playerInput.actions["Shoot"];
        switchWeaponAction = playerInput.actions["Switching"];
        if (switchWeaponAction != null)
        {
            switchWeaponAction.performed += OnSwitchWeapon;
        }
        reloadAction = playerInput.actions["Reload"];
        UseConsumable = playerInput.actions["UseConsumable"];
        consumable1Action = playerInput.actions["SelectConsumable1"];
        consumable2Action = playerInput.actions["SelectConsumable2"];
        consumable3Action = playerInput.actions["SelectConsumable3"];
        Interact = playerInput.actions["Interact"];
        DropWeapons = playerInput.actions["Drop"];
        if (weaponArm != null)
        {
            weaponArm.SetActive(false);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalCameraY = Camera.main.transform.localPosition.y;
        timer = 0f;
        bobbingOffset = 0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;


        EquipWeapon(0);
        //UpdateArmVisibility();


        weaponArm.SetActive(false);
    }
    public void JumpPadBoost(float force)
    {
        jumpVelocity.y = force;
        Debug.Log("JumpPad Boost Applied!");
    }
    // Update is called once per frame
    void Update()
    {
        Look();



        // Get movement input
        Vector2 input = moveAction.ReadValue<Vector2>();

        move = transform.right * input.x + transform.forward * input.y;
        move = Vector3.ClampMagnitude(move, 1f);

        // Walking / running speed
        if (runAction.IsPressed())
        {
            currentSpeedMultiplier = sprintSpeedMultiplier;
        }
        else
        {
            currentSpeedMultiplier = walkSpeedMultiplier;
        }

        speed = Mathf.Lerp(
            speed,
            moveSpeed * currentSpeedMultiplier,
            moveSpeedTransition * Time.deltaTime
        );

        // Handle crouching and slide initiation
        Crouch();

        // Handle jumping
        if (!isSliding)
        {
            Jump();
        }

        // Handle gravity
        if (characterController.isGrounded && jumpVelocity.y < 0)
        {
            jumpVelocity.y = -5f;
        }

        jumpVelocity.y += gravity * Time.deltaTime;
        CheckSlope();

        // Calculate horizontal movement
        Vector3 horizontalMovement;

        if (isSliding)
        {
            float crouchSpeed = moveSpeed * crouchSpeedMultiplier;

            slideSpeed = Mathf.MoveTowards(
                slideSpeed,
                crouchSpeed,
                slideFriction * Time.deltaTime
            );

            horizontalMovement = slideDirection * slideSpeed;

            if (slideSpeed <= crouchSpeed)
            {
                isSliding = false;
            }
        }
        else if (crouchAction.IsPressed())
        {
            horizontalMovement = move * moveSpeed * crouchSpeedMultiplier;
        }
        else
        {
            horizontalMovement = move * speed;
        }

        Vector3 finalMovement = horizontalMovement + jumpVelocity + slopeSlideVelocity;

        // Apply movement ONCE
        characterController.Move((finalMovement + jumpVelocity) * Time.deltaTime);
        Shoot();
        Reload();
        SwitchConsumables();
        UseConsumables();
        if (currentWeapon != null)
        {
            weaponUI.UpdateWeaponUI(currentWeapon.weaponData);
            InvokeAmmoChanged();
        }
        else
        {
            weaponUI.UpdateWeaponUI(null);
            OnAmmoChanged?.Invoke(0, 0);
        }

        if (Interact.WasPressedThisFrame())
        {
            if (currentVendingMachine != null)
            {
                currentVendingMachine.DispenseRandomWeapon();
            }
        }
        if (DropWeapons.WasPressedThisFrame())
        {
            DropCurrentWeapon();
        }


    }
    private void LateUpdate()
    {
        HandleCameraPitch();
        HandleCameraBob();

    }

    public void Look()
    {
        mouseDelta = lookAction.ReadValue<Vector2>();
        float mouseX = mouseDelta.x * 10 * Time.deltaTime;
        // Rotate the camera vertically and the player horizontally
        transform.Rotate(Vector3.up * mouseX);
    }
    public void Jump()
    {
        if (jumpAction.IsPressed() && characterController.isGrounded)
        {
            jumpVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void Crouch()
    {
        if (crouchAction.IsPressed())
        {
            characterController.height = crouchHeight;
            characterController.center =
                normalCenter - Vector3.up * (normalHeight - crouchHeight) / 2f;

            // Start sliding if moving fast enough
            if (crouchAction.WasPressedThisFrame())
            {
                Vector3 velocity = characterController.velocity;
                velocity.y = 0f;

                if (velocity.magnitude >= slideThreshold)
                {
                    StartSlide(velocity);
                }
            }
        }
        else
        {
            characterController.height = normalHeight;
            characterController.center = normalCenter;

            isSliding = false;
        }
    }

    private void HandleCameraPitch()
    {
        //float mouseY = mouseDelta.y * 10 * Time.deltaTime;
        //cameraPitch -= mouseY;
        //cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90);
        //Camera.main.transform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);

        float mouseY = mouseDelta.y * 10f * Time.deltaTime;

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

        cameraRecoil.SetLookPitch(cameraPitch);
    }


    private void HandleCameraBob()
    {
        if (!characterController.isGrounded) return;
        Transform cameraTransform = Camera.main.transform;
        bool isMoving = move.magnitude > 0;
        if (isMoving)
        {
            // Increment the bobbing timer as player is moving
            timer += Time.deltaTime * bobFrequency * currentSpeedMultiplier;
            // Calculate the new Y position for camera bobbing using a sine wave
            bobbingOffset = Mathf.Sin(timer) * bobAmplitude;
        }
        else
        {
            bobbingOffset = Mathf.Lerp(bobbingOffset, 0, Time.deltaTime);
        }
        cameraTransform.localPosition = new Vector3(cameraTransform.localPosition.x, originalCameraY + bobbingOffset, cameraTransform.localPosition.z);

    }

    private void StartSlide(Vector3 velocity)
    {
        isSliding = true;

        slideDirection = velocity.normalized;

        slideSpeed = velocity.magnitude * 2.0f;

        Debug.Log("SLIDE STARTED! Speed: " + slideSpeed);
    }
    public void Shoot()
    {
        if (currentWeapon == null || currentWeapon.IsReloading)
            return;

        if (shootAction == null)
        {
            Debug.LogError("Shoot Action is NULL!");
            return;
        }

        if (currentWeapon == null)
        {
            Debug.LogError("No weapon equipped!");
            return;
        }


        if (currentWeapon is BlackHoleGun)
            return;


        if (currentWeapon is LaserPlasmaGun)
        {
            if (shootAction.WasPressedThisFrame())
            {
                if (currentWeapon.CanShoot())
                {
                    currentWeapon.Shoot();
                    InvokeAmmoChanged();
                }
            }

            return;
        }

        if (shootAction.IsPressed())
        {
            if (!currentWeapon.CanShoot())
                return;

            Debug.Log("Shoot input detected!");

            currentWeapon.Shoot();

            InvokeAmmoChanged();
        }





    }

    private void Reload()
    {
        if (currentWeapon == null)
            return;


        if (reloadAction.WasPressedThisFrame())
        {
            currentWeapon.Reload();
            playerAnimator.SetTrigger("Reload");
        }
    }
    private void OnDestroy()
    {
        if (switchWeaponAction != null)
        {
            switchWeaponAction.performed -= OnSwitchWeapon;
        }
    }


    private void OnSwitchWeapon(InputAction.CallbackContext context)
    {
        float scrollInput = context.ReadValue<float>();

        Debug.Log("Scroll detected: " + scrollInput);

        if (scrollInput > 0)
        {
            EquipWeapon((currentWeaponIndex + 1) % 2);
        }
        else if (scrollInput < 0)
        {
            EquipWeapon((currentWeaponIndex - 1 + 2) % 2);
        }
    }
    private void EquipWeapon(int index)
    {
        if (index < 0 || index >= 2)
            return;

        WeaponData weaponData = inventory.GetWeapon(index);

        if (weaponData == null || index == currentWeaponIndex)
            return;

        // Save current weapon ammo before destroying it.
        if (currentWeapon != null)
        {
            inventory.SaveAmmo(currentWeapon);
            Destroy(currentWeaponObject);
        }

        // Instantiate new weapon.
        currentWeaponIndex = index;

        currentWeaponObject = Instantiate(
            weaponData.weaponPrefab,
            weaponHolder
        );

        currentWeaponObject.transform.localPosition = Vector3.zero;
        currentWeaponObject.transform.localRotation = Quaternion.identity;

        currentWeapon = currentWeaponObject.GetComponentInChildren<Weapons>();
        if (currentWeapon is WaterGun waterGun)
        {
            waterGun.SetWaterUI(waterBarUI);
        }
        if (currentWeapon is NanoGun nanoGun)
        {
            nanoGun.SetNanoGunUI(nanoGunUI);
        }
        if (currentWeapon is BallGun gumballGun)
        {
            gumballGun.SetGumballGunUI(gumballGunUI);
        }
        if (currentWeapon is RocketLauncher rocketLauncher)
        {
            rocketLauncher.SetRocketLauncherUI(rocketLauncherUI);
        }
        if (currentWeapon is VoltGun voltGun)
        {
            voltGun.SetVoltGunUI(voltGunUI);
        }

        if (currentWeapon == null)
        {
            Debug.LogError("No Weapons component found on prefab!");
            return;
        }

        // Initialize weapon.
        currentWeapon.Initialize(playerCamera, cameraRecoil);
        UpdateArmVisibility();

        // Restore BOTH ammo values.
        currentWeapon.SetAmmo(inventory.GetAmmo(weaponData));

        currentWeapon.reserveAmmo =
            inventory.GetReserveAmmo(weaponData);

        // Update UI.
        InvokeAmmoChanged();

        Debug.Log(
            "Equipped: " + weaponData.weaponName +
            " | Magazine: " + currentWeapon.ammoCount +
            " | Reserve: " + currentWeapon.reserveAmmo
        );
    }
    private void UseConsumables()
    {
        if (UseConsumable.WasPressedThisFrame())
        {
            inventoryConsumables.UseSelectedConsumable(throwPoint);
            playerAnimator.SetTrigger("Throw");
            consumableUI?.UpdateUI();
        }




    }

    private void SwitchConsumables()
    {
        if (consumable1Action.WasPressedThisFrame())
        {
            inventoryConsumables.SelectConsumable(0);
            consumableUI?.UpdateUI();
        }
        if (consumable2Action.WasPressedThisFrame())
        {
            inventoryConsumables.SelectConsumable(1);
            consumableUI?.UpdateUI();
        }
        if (consumable3Action.WasPressedThisFrame())
        {
            inventoryConsumables.SelectConsumable(2);
            consumableUI?.UpdateUI();
        }

    }




    private void OnEnable()
    {
        if (pingAction != null)
        {
            pingAction.action.performed += OnPing;
            pingAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pingAction != null)
        {
            pingAction.action.performed -= OnPing;
            pingAction.action.Disable();
        }
    }

    private void OnPing(InputAction.CallbackContext context)
    {
        Scan();
    }

    private void Scan()
    {
        Collider[] enemies = Physics.OverlapSphere(
            transform.position,
            pingRadius,
            enemyLayer
        );

        foreach (Collider enemy in enemies)
        {
            Transform markerPoint = enemy.transform;

            EnemyPingMarker enemyMarker =
                enemy.GetComponentInParent<EnemyPingMarker>();

            if (enemyMarker != null)
            {
                markerPoint = enemyMarker.MarkerPoint;
            }

            CreateMarker(markerPoint);
        }
    }

    private void CreateMarker(Transform target)
    {
        GameObject markerObject = Instantiate(
            pingPrefab,
            pingContainer
        );

        PingUIMarker marker =
            markerObject.GetComponent<PingUIMarker>();

        marker.Initialize(
            target,
            playerCamera,
            pingContainer,
            pingDuration
        );
    }

    public void SetVendingMachine(VendingMachine vendingMachine)
    {
        currentVendingMachine = vendingMachine;
    }

    public void ClearVendingMachine(VendingMachine vendingMachine)
    {
        if (currentVendingMachine == vendingMachine)
        {
            currentVendingMachine = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, pingRadius);
    }

    private void DropCurrentWeapon()
    {
        if (currentWeapon == null || currentWeaponObject == null)
            return;

        // Get the weapon's data and remaining ammo.
        WeaponData data = currentWeapon.weaponData;
        int remainingAmmo = currentWeapon.ammoCount;

        if (data == null || data.droppedWeaponPrefab == null)
        {
            Debug.LogError("Missing WeaponData or dropped weapon prefab!");
            return;
        }

        // Spawn the dropped weapon.
        GameObject droppedObject = Instantiate(
            data.droppedWeaponPrefab,
            dropPoint.position,
            dropPoint.rotation
        );

        // Transfer the weapon data and ammo.
        DroppedWeapon droppedWeapon =
            droppedObject.GetComponent<DroppedWeapon>();

        if (droppedWeapon != null)
        {
            droppedWeapon.Initialize(data, remainingAmmo, currentWeapon.reserveAmmo);
        }
        else
        {
            Debug.LogError("DroppedWeapon component is missing!");
            Destroy(droppedObject);
            return;
        }

        // Apply physics to make the weapon fall away from the player.
        Rigidbody rb = droppedObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 forceDirection =
                dropPoint.forward * dropForce +
                Vector3.up * dropUpwardForce;

            rb.AddForce(forceDirection, ForceMode.Impulse);
        }

        // Remove the weapon from inventory.
        inventory.RemoveWeapon(data);

        // Destroy the weapon currently held by the player.
        Destroy(currentWeaponObject);   

        currentWeaponObject = null;
        currentWeapon = null;
        currentWeaponIndex = -1;
        UpdateArmVisibility();

        // Find another weapon to equip.
        for (int i = 0; i < 2; i++)
        {
            if (inventory.GetWeapon(i) != null)
            {
                EquipWeapon(i);
                return;
            }
        }

        // No weapons remaining.
        OnAmmoChanged?.Invoke(0, 0);
        weaponUI.UpdateWeaponUI(null);

        Debug.Log("Weapon dropped!");
    }

    private void CheckSlope()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.2f;

        if (Physics.Raycast(rayOrigin,Vector3.down,out RaycastHit hit,slopeCheckDistance))
        {
            currentSlopeAngle = Vector3.Angle(
                hit.normal,
                Vector3.up
            );

            if (currentSlopeAngle > slopeSlideThreshold)
            {
                slopeSlideDirection = Vector3.ProjectOnPlane(
                    Vector3.down,
                    hit.normal
                ).normalized;

                slopeSlideVelocity = Vector3.MoveTowards(
                    slopeSlideVelocity,
                    slopeSlideDirection * maxSlopeSlideSpeed,
                    slopeSlideAcceleration * Time.deltaTime
                );
            }
            else
            {
                slopeSlideVelocity = Vector3.MoveTowards(
                    slopeSlideVelocity,
                    Vector3.zero,
                    slopeSlideAcceleration * Time.deltaTime
                );
            }
        }
        else
        {
            slopeSlideVelocity = Vector3.zero;
        }
    }


}
