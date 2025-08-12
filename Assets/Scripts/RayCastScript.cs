using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor;

public class RayCastScript : MonoBehaviour
{
    public TMP_Text coordinateText;
    public Material hoverMaterial;
    public Material normalMaterial;
    public Material blockedMaterial;
    private Renderer lastRenderer;

    public ObstacleData obstacleData;

    // Update is called once per frame
    void Update()
    {
    RaycastHit hit;
    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

    if(Physics.Raycast(ray, out hit)){
        
        BlockProperties blockProps = hit.collider.gameObject.GetComponent<BlockProperties>();

        if(blockProps != null){
            int i = Mathf.RoundToInt(blockProps.unitPosition.unitPositionx);
            int j = Mathf.RoundToInt(blockProps.unitPosition.unitPositiony);

            coordinateText.text = $"X:{i}, Y:{j}";

            Renderer lRend = hit.collider.gameObject.GetComponent<Renderer>();
            if(lRend != null){
                if(lastRenderer != null && lastRenderer != lRend){
                    lastRenderer.material = normalMaterial;
                }

                if(lastRenderer != lRend){
                    normalMaterial = lRend.material;
                    lRend.material = hoverMaterial;
                    lastRenderer = lRend;
                }
            }

                if (Input.GetMouseButtonDown(0))
                {
                    int index = i * 10 + j;
                    obstacleData.obstacles[index] = !obstacleData.obstacles[index];

                    lRend.material = obstacleData.obstacles[index] ? blockedMaterial : normalMaterial;
            }
        }
    }
    else{
        if (lastRenderer != null)
    {
        BlockProperties blockProps = lastRenderer.GetComponent<BlockProperties>();
        int i = Mathf.RoundToInt(blockProps.unitPosition.unitPositionx);
        int j = Mathf.RoundToInt(blockProps.unitPosition.unitPositiony);
        int index = i * 10 + j;

        // Only revert if it's NOT blocked
        if (!obstacleData.obstacles[index])
        {
            lastRenderer.material = normalMaterial;
        }

        lastRenderer = null;
    }

            coordinateText.text = "";
    }
    }
}
