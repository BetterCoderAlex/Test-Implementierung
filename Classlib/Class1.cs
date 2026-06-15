namespace Classlib;

public class Furniture
{   
    private string title_;
    private string typeOfUse_;
    private float age_;
    private float price_;

    public Furniture(string title){
        title_ = title;
    }

    public string title{
        get{
            return title_;
        }
        set{
            title_ = value;
        }
    }
    public string typeOfUse{
        get{
            return typeOfUse_;
        }
        set{
            typeOfUse_ = value;
        }
    }
    public float age{
        get{
            return age_;
        }
        set{
            if (value <= 0)
                throw new ArgumentException("Value must be greater than 0!");

            age_ = value;
        }
    }
    public float price{
        get{
            return price_;
        }
        set{
            if (value <= 0)
                throw new ArgumentException("Value must be greater than 0!");
            
            price_ = value;
        }
    }
}
