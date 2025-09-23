package _2_ThreadPool;

public class NumberPrinter implements Runnable {

    private final int number;

    public NumberPrinter(int number){
        this.number = number;
    }

    @Override
    public void run() {
        printNumber();
    }

    private  void  printNumber(){
        System.out.println(this.number +
                            "Printed from " +
                            Thread.currentThread().getName());
    }
}
