using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RayCastScript : MonoBehaviour
{
    public TMP_Text coordinateText;
    public Material selected;
    public Material notSelected;
    private Renderer last;

    // Update is called once per frame
    void Update()
    {
    RaycastHit hit;
    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

    if(Physics.Raycast(ray, out hit)){
        
        BlockProperties blockProps = hit.collider.gameObject.GetComponent<BlockProperties>();

        if(blockProps != null){
            float i = blockProps.unitPosition.unitPositionx;
            float j = blockProps.unitPosition.unitPositiony;

            coordinateText.text = $"X:{i}, Y:{j}";

            Renderer lRend = hit.collider.gameObject.GetComponent<Renderer>();
            if(lRend != null){
                if(last != null && last != lRend){
                    last.material = notSelected;
                }

                if(last != lRend){
                    notSelected = lRend.material;
                    lRend.material = selected;
                    last = lRend;
                }
            }

            
        }
    }
    else{
        if (last != null)
            {
                last.material = notSelected;
                last = null;
            }

            coordinateText.text = "";
    }
    }
}
