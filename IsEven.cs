namespace Create_and_Use_an_Extension_Method
{
    public static class IsEven
    {
        public static bool IsEvenNumber(this int number )   
        {
            return number % 2 == 0;
            
            if (number % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        
    }
}
