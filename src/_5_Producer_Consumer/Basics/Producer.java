package _5_Producer_Consumer.Basics;

public class Producer implements  Runnable {
    private Store store;

    public Producer(Store store) {
        this.store = store;
    }


    @Override
    public void run() {

        while (true){
            synchronized (store){
                var maxSize = store.getStoreSize();
                var currentSize = store.getItems().size();
                if(currentSize < maxSize){
                    store.addItem(new Object());
                }
            }
        }

    }
}
