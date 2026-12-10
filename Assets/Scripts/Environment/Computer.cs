using Environment;
using TMPro;
using UnityEngine;
using static Computer;

public class Computer : MonoBehaviour {

    [SerializeField] float interactionRange = 5f;
    [SerializeField] TextMeshProUGUI interactionText;
    IInteractable currentTargetedInteractable;
    [SerializeField] private TextAsset jsonFile;
    [SerializeField] private Camera playerCamera;

    public class EmployeeArray {

    public Employee[] employees;

}
public class Employee {
    public string name;
    public bool EmployeeID;
    public bool roomClearance;
}

    public void Update() {
        UpdateCurrentInteractable();
        UpdateInteractionText();
        CheckForInteractionInput();
    }
    void UpdateCurrentInteractable() {

        var ray = playerCamera.ViewportPointToRay(/*Input.mousePosition*/new Vector2(0.5f, 0.5f));
        Physics.Raycast(ray, out var hit, interactionRange);

        currentTargetedInteractable = hit.collider?.gameObject.GetComponentInParent<IInteractable>();
    }
    void UpdateInteractionText() {

        if(currentTargetedInteractable == null) {

            interactionText.text = string.Empty;
            return;
             
        }
        interactionText.text = currentTargetedInteractable.InteractMessage;
    }

    void CheckForInteractionInput() {

        if(currentTargetedInteractable != null && Input.GetKeyDown(KeyCode.E)) {
            currentTargetedInteractable.OnInteract();
        }
    }


    public void OnInteract() {
        if(jsonFile == null) {
            Debug.LogWarning("JSON file is not assigned.");
            return;
        }

        EmployeeArray employeeArray = JsonUtility.FromJson<EmployeeArray>(jsonFile.text);

        if(employeeArray == null || employeeArray.employees.Length == 0) {
            Debug.LogWarning("No employees found in the JSON file.");
            return;
        }
        foreach(Employee employee in employeeArray.employees) {
            Debug.Log("Name: " + employee.name);
            Debug.Log("Employee ID: " + employee.EmployeeID);
            Debug.Log("Engine Room Clearance: " + employee.roomClearance);
        }
        //    foreach(Employee employee in employeeArray.employees) {
        //    Debug.Log($"Name: {employee.name}, Employee ID: {employee.EmployeeID}, Room Clearance: {employee.roomClearance}");
        //}
    }
}








   

    //public void OnInteract() {
    //    OnInteract();
    //}

//    public void OnInteract(EmployeeArray employeeArray) {
//        if(jsonFile == null) {
//            return;
//        }

//        Employee[] employees = JsonUtility.FromJson<Employee[]>(jsonFile.text)?.employees;

//        if(employees != null && employees.Length <= 0) {
//            return;
//        }
//        foreach(Employee employee in employees) {
//            Debug.Log("Name: " + employee.name);
//            Debug.Log("Employee ID: " + employee.EmployeeID);
//            Debug.Log("Engine Room Clearance: " + employee.roomClearance);
//        }

//    }
//}
//}

   
