
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class ParticleFrame2D : UdonSharpBehaviour
{
    [SerializeField]
    private UdonLineArray myLineArray; // Array of UdonLineArray components to draw the frame
    [SerializeField]
    private Vector3 simSize = new Vector3(3.84f, 1.96f, 0.5f); // Size of the simulation area in meters
    [SerializeField]
    private float slitWidth = 0.1f; // Width of the slit in meters
    [SerializeField]
    private float slitPitch = 0.2f; // Pitch of the slit in meters
    [SerializeField]
    private float slitOffset = 0.2f; // Distance of the slit from x=0 in meters
    [SerializeField] int slitCount = 0; // Number of slits
    private bool sizeChanged = true;
    [SerializeField]
    private bool slitsChanged = false; // Flag to indicate if slits have changed
    [SerializeField, UdonSynced, FieldChangeCallback(nameof(WorldScale))]
    private float worldScale = 10.0f; // Scale of the world, used for scaling the simulation area

    [SerializeField, FieldChangeCallback(nameof(SimScale)), Range(1f, 10f)]
    private float simScale = 1.0f; // Scale of the simulation area, used for scaling the simulation area
    private float WorldScale
    {
        get => worldScale;
        set
        {
            worldScale = value;
            initFrame();
        }
    }

    
    public Vector3 SimSize
    {
        get => simSize;
        set
        {
            if (simSize != value)
            {
                simSize = value;
                sizeChanged = true;
                initFrame();
            }
        }
    }

    [SerializeField]
    private Vector3[] lineVertices;
   // [SerializeField]
   // private int visibleBarCount = 0;
   // [SerializeField]
   // int visibleSlitCount = 0;
   // [/SerializeField]
   // private float SideBarLength = 0;
    private void initFrame()
    {
        {
            if (myLineArray != null)
                myLineArray.LineScale = worldScale / 10f;
            if (!sizeChanged && !slitsChanged)
                return; // No changes to apply, exit early

            float scaledSlitWidth = slitWidth / simScale;
            float scaledSlitPitch = slitPitch / simScale;
            float scaledSlitOffset = slitOffset / simScale;
            // Calculate number if visible bars
            bool slitsCentred = (slitCount % 2) == 1;
            int maxVisibleBars = 0;
            if (slitsCentred)
            {
                maxVisibleBars = 2 * Mathf.FloorToInt((SimSize.y + scaledSlitWidth) / (2*scaledSlitPitch));
            }
            else
            {
                maxVisibleBars = 1 + 2* Mathf.FloorToInt((SimSize.y + scaledSlitWidth - scaledSlitPitch) / (2*scaledSlitPitch));
            }
            int visibleBars = Mathf.Min(Mathf.Max(slitCount - 1,1), maxVisibleBars);
          
            int visibleSlits = Mathf.Min(slitCount, visibleBars +  1 );

            int gratingLines = visibleBars;
            float visGratingWidth = (visibleSlits - 1) * scaledSlitPitch + scaledSlitWidth;

            Vector2 halfDims = simSize / 2;
            // Fit grating inside side bars 
            // Edd end lines
            float halfGratingWidth = visGratingWidth * 0.5f;
            float slitPos = -halfDims.x + scaledSlitOffset;
            float sideBarLength = simSize.y * 0.5f - halfGratingWidth;
            bool hasSidebars = (sideBarLength > 0.001f);
            
            lineVertices = new Vector3[(4 + gratingLines + (hasSidebars ? 2 : 0)) * 2];

            int v = 0;
            lineVertices[v++] = new Vector3(-halfDims.x, -halfDims.y, 0);
            lineVertices[v++] = new Vector3(halfDims.x, -halfDims.y, 0);
            lineVertices[v++] = new Vector3(-halfDims.x, halfDims.y, 0);
            lineVertices[v++] = new Vector3(halfDims.x, halfDims.y, 0);
            lineVertices[v++] = new Vector3(-halfDims.x, -halfDims.y, 0);
            lineVertices[v++] = new Vector3(-halfDims.x, halfDims.y, 0);
            lineVertices[v++] = new Vector3(halfDims.x, -halfDims.y, 0);
            lineVertices[v++] = new Vector3(halfDims.x, halfDims.y, 0);
            if (gratingLines > 0)
            {
                if (hasSidebars)
                {
                    lineVertices[v++] = new Vector3(slitPos, -halfDims.y, 0);
                    lineVertices[v++] = new Vector3(slitPos, -halfDims.y + sideBarLength, 0);
                    lineVertices[v++] = new Vector3(slitPos, halfDims.y, 0);
                    lineVertices[v++] = new Vector3(slitPos, halfDims.y - sideBarLength, 0);
                }
                float barStart = -halfDims.y + sideBarLength + scaledSlitWidth;
                float barLength = (scaledSlitPitch - scaledSlitWidth);
                for (int i = 0; i < visibleBars; i++)
                {
                    lineVertices[v++] = new Vector3(slitPos, barStart, 0);
                    lineVertices[v++] = new Vector3(slitPos, barStart + barLength, 0);
                    barStart += scaledSlitPitch;
                }
            }
            slitsChanged = false;
            sizeChanged = false;
            if (myLineArray != null)
            {
                myLineArray.LineVertices = lineVertices;
            }
        }
    }

    public float SlitWidth
    {
        get => slitWidth;
        set
        {
            slitsChanged |= (slitWidth != value);
            {
                slitWidth = value;
            }
        }
    }

    public float SlitPitch
    {
        get => slitPitch;
        set
        {
            slitsChanged |= (slitPitch != value);
            {
                slitPitch = value;
            }
        }
    }

    public float SlitOffset
    {
        get => slitOffset;
        set
        {
            slitsChanged |= (slitOffset != value);
            {
                slitOffset = value;
            }
        }
    }

    public int SlitCount
    {
        get => slitCount;
        set
        {
            slitsChanged |= (slitCount != value);
            {
                slitCount = value;
            }
        }
    }


    public float SimScale
    {

        get => simScale;
        set
        {
            value = Mathf.Clamp(value, 1f, 10f);
            slitsChanged |= (simScale != value);
            simScale = value;
            initFrame();
        }
    }

    public void SetGratingParams(Vector2 frameSize, int numSlits, float gapWidth, float gapPitch, float gratingOffset, float scale)
    {
        simSize = frameSize;
        slitCount = numSlits;
        slitWidth = gapWidth;
        slitPitch = gapPitch;
        slitOffset = gratingOffset;
        SimScale = scale;
        slitsChanged = true;
        initFrame();
    }

#if UNITY_EDITOR
    public void OnValidate()
    {
        sizeChanged = true;
        initFrame();

    }
#endif
    // Start is called before the first frame update
    void OnEnable()
    {
        initFrame();
    }

    // Update is called once per frame
    void Update()
    {
        if (slitsChanged || sizeChanged)
            initFrame();
    }
}
