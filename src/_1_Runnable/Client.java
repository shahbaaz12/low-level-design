package _1_Runnable;

public class Client {
    public static void main(String[] args) {
        // Printing numbers in separate Threads
        System.out.println("Start");
        for(int i = 0; i < 100; i++){
            var np = new NumberPrinter(i);
            var thread  = new Thread(np);
            thread.start();
        }
        System.out.println("End");

    }
}
