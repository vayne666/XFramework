//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using XFrame;

//public class Test : MonoBehaviour {
//    // Start is called before the first frame update
//    void Start() {
//        E1 e = new E1();
//        Debug.Log(e.i);
//    }

//    // Update is called once per frame
//    void Update() {

//    }
//}

//public class EBase {
//    public int i = 0;
//    public EBase() {
//        Debug.Log("基类无参构造");
//        i = 1;
//    }
//    public EBase(int i) {
//        Debug.Log("基类有参构造");
//        this.i = i;
//    }
//}

//public class E1 : EBase {
//    public E1() {
//        Debug.Log("子类无参构造");
//    }

//    public E1(int i) : base(i) {
//        Debug.Log("子类有参构造");
//    }
//}

