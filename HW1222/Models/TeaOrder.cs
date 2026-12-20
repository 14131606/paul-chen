namespace HW1222.Models
{
    public class TeaOrder
    {
        public string product;
        public int number,price,money;
        public Boolean sugar;
        public TeaOrder InputData5()
        {
            TeaOrder Q = new TeaOrder();
            Q.product = "A2O LITE Photocard";
            Q.number = 9;
            Q.price = 120;
            Q.sugar = true;
            return Q;
        }
        public TeaOrder InputData4()
        {
            TeaOrder Q = new TeaOrder();
            Q.product = "Super Junior-83z 官方服飾";
            Q.number = 2;
            Q.price = 2000;
            Q.sugar = true;
            return Q;
        }
        public TeaOrder InputData3()
        {
            TeaOrder Q = new TeaOrder();
            Q.product = "NewJeans Mini Album";
            Q.number = 5;
            Q.price = 520;
            Q.sugar = false;
            return Q;
        }
        public TeaOrder InputData2()
        {
            TeaOrder Q = new TeaOrder();
            Q.product = "TWICE 迷你吊飾";
            Q.number = 3;
            Q.price = 690;
            Q.sugar = false;
            return Q;
        }
        public TeaOrder InputData()
        {
            TeaOrder Q= new TeaOrder();
            Q.product = "Super Junior 手燈";
            Q.number = 1;
            Q.price = 1680;
            Q.sugar = false;
            return Q;
        }
        public TeaOrder calmoney(TeaOrder X)
        {
            X.money = X.price * X.number;
            return X;
        }
    }
}
