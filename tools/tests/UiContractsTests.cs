using System;
using System.Collections.Generic;
using System.Reflection;
using Project.UI;
using Project.Data;
namespace UnityEngine {
 public class Object {public static implicit operator bool(Object o)=>o!=null;public static bool operator !(Object o)=>o==null;}
 public class GameObject:Object { Dictionary<Type,Component> parts=new Dictionary<Type,Component>(); public T GetComponent<T>() where T:Component=>parts.TryGetValue(typeof(T),out var c)?(T)c:null; public T AddComponent<T>() where T:Component,new(){var c=new T();c.gameObject=this;parts[typeof(T)]=c;return c;} }
 public class Component:Object {public GameObject gameObject;public T GetComponent<T>() where T:Component=>gameObject.GetComponent<T>();}
 public class MonoBehaviour:Component{} public class ScriptableObject:Object{}
 public class CreateAssetMenuAttribute:Attribute {public string fileName,menuName;}
 public class HeaderAttribute:Attribute{public HeaderAttribute(string s){}}
 public class TooltipAttribute:Attribute{public TooltipAttribute(string s){}}
 public struct Color{public float r,g,b,a;public Color(float r,float g,float b,float a=1){this.r=r;this.g=g;this.b=b;this.a=a;}public static Color Lerp(Color a,Color b,float t)=>new Color(a.r+(b.r-a.r)*t,a.g+(b.g-a.g)*t,a.b+(b.b-a.b)*t);}
 public static class Time{public static float unscaledDeltaTime=.1f;}
 public static class Mathf{public static bool Approximately(float a,float b)=>Math.Abs(a-b)<.00001;public static float Max(float a,float b)=>Math.Max(a,b);public static int Max(int a,int b)=>Math.Max(a,b);public static int RoundToInt(float x)=>(int)Math.Round(x);public static float Lerp(float a,float b,float t)=>a+(b-a)*Math.Clamp(t,0,1);public static float SmoothStep(float a,float b,float t){t=Math.Clamp(t,0,1);return a+(b-a)*t*t*(3-2*t);}}
}
namespace UnityEngine.UI{public class Text:UnityEngine.Component{public string text;public UnityEngine.Color color=new UnityEngine.Color(1,1,1);}}
namespace Project.UI{public static class SharedSettings{public static bool IsPaused;}}
class UiContractsTests{
 static void Check(bool b,string s){if(!b)throw new Exception(s);}
 static void Tick(UnityEngine.UI.Text t){typeof(AnimatedCounter).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(t.GetComponent<AnimatedCounter>(),null);}
 static UnityEngine.UI.Text Label()=>new UnityEngine.GameObject().AddComponent<UnityEngine.UI.Text>();
 static void Main(){
  var t=Label();AnimatedCounter.Wallet(t,100,"test-wallet");Tick(t);Check(t.color.r==1,"first display stays normal");
  AnimatedCounter.Wallet(t,120,"test-wallet");for(int i=0;i<4;i++)Tick(t);Check(t.color.g==1&&t.color.r<.3,"increase is green");for(int i=0;i<20;i++)Tick(t);Check(t.color.r==1,"restores normal after hold");
  AnimatedCounter.Wallet(t,50,"test-wallet");Tick(t);Check(t.color.r==1&&t.text==50.ToString("N0"),"decrease immediately normal");
  var reopened=Label();AnimatedCounter.Wallet(reopened,80,"test-wallet");for(int i=0;i<4;i++)Tick(reopened);Check(reopened.color.r<.3,"new screen remembers prior wallet");
  var b=new GameBalance();var expected=new[]{3,10,20,5,10,20};for(int level=1;level<=6;level++)Check(b.WavesForLevel(level)==expected[level-1],"chapter waves "+level);b.WavesPerLevel=7;Check(b.WavesForLevel(1)==7&&b.WavesForLevel(2)==10&&b.WavesForLevel(3)==20,"serialized default applies to 1-1, explicit chapters stay fixed");
  foreach(int pity in new[]{1,80,int.MaxValue})foreach(int since in new[]{0,1,79,80,81,int.MaxValue})Check(PityExpression.Remaining(pity,since)>=1,"pity underflow");
  Check(PityExpression.Remaining(80,79)==1&&PityExpression.Remaining(80,80)==1&&PityExpression.Remaining(80,0)==80,"pity boundaries");
  Console.WriteLine("PASS: production wallet first/increase/decrease/reopen/restore; production waves1-5; source-bound pity boundaries.");
 }
}
