
using UnityEngine;

namespace Assignment.StudentSolution.LCT05
{
    public class Animal
    {
        // virtual อนุญาตให้ Class ลูกเขียนทับ Method นี้ได้
        public virtual void MakeSound()
        {
            Debug.Log("Generic animal sound");
        }
    }

    public class Dog : Animal
    {
        // override คือการเขียนทับ Method จาก Class แม่
        public override void MakeSound()
        {
            Debug.Log("Woof!");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Debug.Log("Meow!");
        }
    }

    public class LCT05VirtualOverride
    {
        public void Start()
        {
            // สร้าง Object Dog และเรียก MakeSound()
            Dog dog = new Dog();
            dog.MakeSound();

            // สร้าง Object Cat และเรียก MakeSound()
            Cat cat = new Cat();
            cat.MakeSound();

            // สร้าง Object Animal และเรียก MakeSound()
            Animal animal = new Animal();
            animal.MakeSound();
        }
    }
}
