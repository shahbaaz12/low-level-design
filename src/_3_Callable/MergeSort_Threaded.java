package _3_Callable;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Future;

public class MergeSort_Threaded implements Callable<List<Integer>> {

    private List<Integer> arr;
    private ExecutorService ex;

    MergeSort_Threaded(List<Integer> arr, ExecutorService ex) {
        this.arr = arr;
        this.ex = ex;
    }

    @Override
    public List<Integer> call() throws Exception {
        //Base condition
        if (arr.size() == 1) return arr;  // Indicates single element is sorted

        var mid = arr.size() / 2;

        // Split in 2 arrays
        var left = new ArrayList<Integer>();
        var right = new ArrayList<Integer>();

        for (int i = 0; i < mid; i++) {
            left.add(arr.get(i));
        }

        for (int i = mid; i < arr.size(); i++) {
            right.add(arr.get(i));
        }

        //Sort each half independently
        MergeSort_Threaded sortLeft = new MergeSort_Threaded(left, ex);
        MergeSort_Threaded sortRight = new MergeSort_Threaded(right, ex);


        //Submit the sorter to the thread pool
        //Returns a sorted half
        //Similar to Promise resolution


        Future<List<Integer>> leftSorter = ex.submit(sortLeft);
        Future<List<Integer>> rightSorter = ex.submit(sortRight);

        //Extract the sorted result from promise/future
        List<Integer> sortedLeftHalf = leftSorter.get();
        List<Integer> sortedRightHalf = rightSorter.get();


        //Merge the two sorted halves
        var ans = new ArrayList<Integer>();
        int i = 0, j = 0;

        while (i < sortedLeftHalf.size() && j < sortedRightHalf.size()) {
            if (sortedLeftHalf.get(i) <= sortedRightHalf.get(j)) {
                ans.add(sortedLeftHalf.get(i));
                i++;

            } else {
                ans.add(sortedRightHalf.get(j));
                j++;
            }
        }
        while (i < sortedLeftHalf.size()) {
            ans.add(sortedLeftHalf.get(i));
            i++;
        }
        while (j < sortedRightHalf.size()) {
            ans.add(sortedRightHalf.get(j));
            j++;
        }
        return ans;

    }
}
