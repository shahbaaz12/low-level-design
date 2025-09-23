package _5_Producer_Consumer.Basics;

public class Consumer implements  Runnable {
    private Store store;

    public Consumer(Store store) {
        this.store = store;
    }


    @Override
    public void run() {

        while (true){
            synchronized (store){
                 var currentSize = store.getItems().size();
                if(currentSize > 0){
                    store.removeItem();
                }
            }
        }

    }
}
