package _3_Callable;


import java.util.List;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;

public class Client {
    public static void main(String[] args) throws ExecutionException, InterruptedException {

         System.out.println("Start");

        List<Integer> list = List.of(8, 1 , 6 , 2 , 3 , 9 ,7 , 5);
        ExecutorService ex = Executors.newFixedThreadPool(17);
        var arraySorter = new MergeSort_Threaded(list, ex);



        Future<List<Integer>> arrayFuture =  ex.submit(arraySorter);
        List<Integer> x =  arrayFuture.get();
        System.out.println(x);

    }
}
